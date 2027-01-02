using CSharpFunctionalExtensions;
using HSoft.SurfllarSchool.Application.Common;
using HSoft.SurfllarSchool.Application.Models.Statistics;
using HSoft.SurfllarSchool.Application.Repositories;
using HSoft.SurfllarSchool.Domain.Enumerations;
using Mediator;

namespace HSoft.SurfllarSchool.Application.Queries.Statistics
{
    internal sealed class GetStatisticsQueryHandler : IRequestHandler<GetStatisticsQuery, Result<StatisticsResponse, AppError>>
    {
        private readonly IStatisticsRepository _statisticsRepository;

        public GetStatisticsQueryHandler(IStatisticsRepository statisticsRepository)
        {
            _statisticsRepository = statisticsRepository;
        }

        public async ValueTask<Result<StatisticsResponse, AppError>> Handle(GetStatisticsQuery request, CancellationToken cancellationToken)
        {
            var from = request.From;
            var to = request.To;

            var classes = await _statisticsRepository.GetClassesAsync(from, to, cancellationToken);
            var classIds = classes.Select(c => c.ClassId).ToList();
            var enrollments = await _statisticsRepository.GetEnrollmentsAsync(classIds, cancellationToken);
            var expenses = await _statisticsRepository.GetExpensesAsync(from, to, cancellationToken);

            var paidByClass = enrollments
                .Where(e => e.Status is EnrollmentStatus.CompletedAndPaid or EnrollmentStatus.PaidPendingCompletion)
                .GroupBy(e => e.ClassId)
                .ToDictionary(g => g.Key, g => g.Count());

            decimal income = 0m;
            var incomeByMonitor = new Dictionary<Guid, (string Name, decimal Income)>();
            var incomeBySpot = new Dictionary<string, decimal>();

            foreach (var surfClass in classes)
            {
                var classIncome = surfClass.Price * paidByClass.GetValueOrDefault(surfClass.ClassId);
                if (classIncome == 0m)
                    continue;

                income += classIncome;

                var monitor = incomeByMonitor.TryGetValue(surfClass.MonitorId, out var existing)
                    ? (existing.Name, existing.Income + classIncome)
                    : (surfClass.MonitorName, classIncome);
                incomeByMonitor[surfClass.MonitorId] = monitor;

                var spot = surfClass.Spot.Trim();
                incomeBySpot[spot] = incomeBySpot.GetValueOrDefault(spot) + classIncome;
            }

            var totalExpenses = expenses.Sum(e => e.Amount);
            var profit = income - totalExpenses;

            var totalEnrollments = enrollments.Count;
            var cancelledEnrollments = enrollments.Count(e => e.Status == EnrollmentStatus.Cancelled);
            var cancellationRate = Percentage(cancelledEnrollments, totalEnrollments);

            var nonCancelledByStudent = enrollments
                .Where(e => e.Status != EnrollmentStatus.Cancelled)
                .GroupBy(e => e.StudentId)
                .ToDictionary(g => g.Key, g => g.Count());

            var activeStudents = nonCancelledByStudent.Count;
            var repeatingStudents = nonCancelledByStudent.Count(kv => kv.Value >= 2);
            var repeatRate = Percentage(repeatingStudents, activeStudents);

            var statuses = new StatisticsEnrollmentStatuses(
                enrollments.Count(e => e.Status == EnrollmentStatus.Reserved),
                enrollments.Count(e => e.Status == EnrollmentStatus.CompletedAndPaid),
                enrollments.Count(e => e.Status == EnrollmentStatus.CompletedPendingPayment),
                enrollments.Count(e => e.Status == EnrollmentStatus.PaidPendingCompletion),
                cancelledEnrollments);

            var (granularity, bucketStarts, bucketIndex) = BuildBuckets(from, to);
            var bucketIncome = new decimal[bucketStarts.Count];
            var bucketExpenses = new decimal[bucketStarts.Count];

            foreach (var surfClass in classes)
            {
                var classIncome = surfClass.Price * paidByClass.GetValueOrDefault(surfClass.ClassId);
                if (classIncome == 0m)
                    continue;

                var date = DateOnly.FromDateTime(surfClass.ScheduledAt);
                var index = bucketIndex(date);
                if (index >= 0)
                    bucketIncome[index] += classIncome;
            }

            foreach (var expense in expenses)
            {
                var index = bucketIndex(expense.ExpenseDate);
                if (index >= 0)
                    bucketExpenses[index] += expense.Amount;
            }

            var series = bucketStarts
                .Select((start, i) => new StatisticsSeriesPoint(
                    start,
                    bucketIncome[i],
                    bucketExpenses[i],
                    bucketIncome[i] - bucketExpenses[i]))
                .ToList();

            var response = new StatisticsResponse(
                from,
                to,
                granularity,
                new StatisticsSummary(
                    income,
                    totalExpenses,
                    profit,
                    totalEnrollments,
                    cancelledEnrollments,
                    cancellationRate,
                    activeStudents,
                    repeatingStudents,
                    repeatRate),
                series,
                statuses,
                new StatisticsStudentRepeat(repeatingStudents, activeStudents - repeatingStudents),
                incomeByMonitor
                    .Select(kv => new StatisticsIncomeByMonitor(kv.Key, kv.Value.Name, kv.Value.Income))
                    .OrderByDescending(x => x.Income)
                    .ThenBy(x => x.MonitorName)
                    .ToList(),
                incomeBySpot
                    .Select(kv => new StatisticsIncomeBySpot(kv.Key, kv.Value))
                    .OrderByDescending(x => x.Income)
                    .ThenBy(x => x.Spot)
                    .ToList());

            return Result.Success<StatisticsResponse, AppError>(response);
        }

        private static decimal Percentage(int part, int total) =>
            total == 0 ? 0m : Math.Round(part * 100m / total, 2, MidpointRounding.AwayFromZero);

        private static (string Granularity, List<DateOnly> BucketStarts, Func<DateOnly, int> BucketIndex) BuildBuckets(DateOnly from, DateOnly to)
        {
            var days = to.DayNumber - from.DayNumber + 1;

            if (days <= 31)
            {
                var starts = Enumerable.Range(0, days).Select(from.AddDays).ToList();
                var lookup = starts.Select((d, i) => (d, i)).ToDictionary(x => x.d, x => x.i);
                return ("day", starts, date => lookup.TryGetValue(date, out var i) ? i : -1);
            }

            if (days <= 120)
            {
                var firstMonday = MondayOf(from);
                var starts = new List<DateOnly>();
                for (var d = firstMonday; d <= to; d = d.AddDays(7))
                    starts.Add(d);

                var lookup = starts.Select((d, i) => (d, i)).ToDictionary(x => x.d, x => x.i);
                return ("week", starts, date => lookup.TryGetValue(MondayOf(date), out var i) ? i : -1);
            }

            var monthStarts = new List<DateOnly>();
            var lastMonth = new DateOnly(to.Year, to.Month, 1);
            for (var d = new DateOnly(from.Year, from.Month, 1); d <= lastMonth; d = d.AddMonths(1))
                monthStarts.Add(d);

            var monthLookup = monthStarts.Select((d, i) => (d, i)).ToDictionary(x => x.d, x => x.i);
            return ("month", monthStarts, date => monthLookup.TryGetValue(new DateOnly(date.Year, date.Month, 1), out var i) ? i : -1);
        }

        private static DateOnly MondayOf(DateOnly date) =>
            date.AddDays(-(((int)date.DayOfWeek + 6) % 7));
    }
}
