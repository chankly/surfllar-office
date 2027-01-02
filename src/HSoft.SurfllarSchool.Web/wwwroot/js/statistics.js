window.surfllarStatistics = (() => {
    const instances = {};
    const currency = new Intl.NumberFormat('es-ES', { style: 'currency', currency: 'EUR' });
    const numberFormat = new Intl.NumberFormat('es-ES', { maximumFractionDigits: 2 });

    function destroy(id) {
        if (instances[id]) {
            instances[id].destroy();
            delete instances[id];
        }
    }

    function destroyAll() {
        Object.keys(instances).forEach(destroy);
    }

    function context(id) {
        const element = document.getElementById(id);
        return element ? element.getContext('2d') : null;
    }

    function renderLine(id, labels, income, expenses, profit) {
        destroy(id);
        const ctx = context(id);
        if (!ctx) return;

        instances[id] = new Chart(ctx, {
            type: 'line',
            data: {
                labels,
                datasets: [
                    {
                        label: 'Ingresos',
                        data: income,
                        borderColor: '#059669',
                        backgroundColor: 'rgba(16, 185, 129, 0.12)',
                        fill: true,
                        tension: 0.35,
                        borderWidth: 2,
                        pointRadius: 3,
                        pointHoverRadius: 5
                    },
                    {
                        label: 'Gastos',
                        data: expenses,
                        borderColor: '#e11d48',
                        backgroundColor: 'rgba(244, 63, 94, 0.08)',
                        fill: true,
                        tension: 0.35,
                        borderWidth: 2,
                        pointRadius: 3,
                        pointHoverRadius: 5
                    },
                    {
                        label: 'Beneficio',
                        data: profit,
                        borderColor: '#4f46e5',
                        backgroundColor: 'rgba(99, 102, 241, 0.10)',
                        fill: true,
                        tension: 0.35,
                        borderWidth: 2,
                        pointRadius: 3,
                        pointHoverRadius: 5
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: { usePointStyle: true, boxWidth: 8 }
                    },
                    tooltip: {
                        callbacks: {
                            label: (item) => `${item.dataset.label}: ${currency.format(item.parsed.y ?? 0)}`
                        }
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        grid: { color: 'rgba(148, 163, 184, 0.2)' },
                        ticks: { callback: (value) => currency.format(value) }
                    },
                    x: { grid: { display: false } }
                }
            }
        });
    }

    function renderDoughnut(id, labels, values, colors) {
        destroy(id);
        const ctx = context(id);
        if (!ctx) return;

        instances[id] = new Chart(ctx, {
            type: 'doughnut',
            data: {
                labels,
                datasets: [{
                    data: values,
                    backgroundColor: colors,
                    borderColor: '#ffffff',
                    borderWidth: 2,
                    hoverOffset: 6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                cutout: '62%',
                plugins: {
                    legend: {
                        position: 'bottom',
                        labels: { usePointStyle: true, boxWidth: 8 }
                    },
                    tooltip: {
                        callbacks: {
                            label: (item) => {
                                const total = item.dataset.data.reduce((sum, value) => sum + (value || 0), 0);
                                const pct = total ? ((item.parsed / total) * 100).toFixed(1).replace('.', ',') : '0,0';
                                return `${item.label}: ${numberFormat.format(item.parsed)} (${pct} %)`;
                            }
                        }
                    }
                }
            }
        });
    }

    function renderBar(id, labels, values, color, horizontal) {
        destroy(id);
        const ctx = context(id);
        if (!ctx) return;

        instances[id] = new Chart(ctx, {
            type: 'bar',
            data: {
                labels,
                datasets: [{
                    data: values,
                    backgroundColor: color,
                    borderRadius: 6,
                    maxBarThickness: 28
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                indexAxis: horizontal ? 'y' : 'x',
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        callbacks: {
                            label: (item) => {
                                const value = horizontal ? (item.parsed.x ?? 0) : (item.parsed.y ?? 0);
                                return currency.format(value);
                            }
                        }
                    }
                },
                scales: {
                    x: horizontal
                        ? {
                            beginAtZero: true,
                            grid: { color: 'rgba(148, 163, 184, 0.2)' },
                            ticks: { callback: (value) => currency.format(value) }
                        }
                        : { beginAtZero: true, grid: { display: false } },
                    y: horizontal
                        ? { grid: { display: false } }
                        : {
                            beginAtZero: true,
                            grid: { color: 'rgba(148, 163, 184, 0.2)' },
                            ticks: { callback: (value) => currency.format(value) }
                        }
                }
            }
        });
    }

    return { renderLine, renderDoughnut, renderBar, destroyAll };
})();
