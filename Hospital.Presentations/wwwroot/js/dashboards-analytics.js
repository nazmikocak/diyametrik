/**
 * Dashboard Analytics
 */

'use strict';

(function () {

    // Risk Of Developing Diabetes Chart
    // --------------------------------------------------------------------
    if (document.querySelector("#risk-of-developing-diabetes-chart") && typeof ApexCharts !== 'undefined' &&
        typeof rsSegments !== 'undefined' && typeof rsTotals !== 'undefined') {

        var riskSegmentationOptions = {
            series: rsTotals,
            chart: {
                type: 'donut',
                height: 215
            },
            labels: rsSegments,
            colors: ['#8c57ff', '#8a8d93', '#56ca00', '#ff4c51', '#ffb400', '#16b1ff'],
            legend: {
                position: 'bottom',
                itemMargin: { horizontal: 7.5 },
                offsetY: 20,
            }
        };

        var chart = new ApexCharts(document.querySelector("#risk-of-developing-diabetes-chart"), riskSegmentationOptions);
        chart.render();

    } else {
        console.error("ApexCharts kütüphanesi yüklenmemiş veya #risk-of-developing-diabetes-chart elemanı bulunamadı.");
    }



    // Glucose Average By Age Chart
    // --------------------------------------------------------------------
    if (document.querySelector("#glucose-average-by-age-chart") && typeof ApexCharts !== 'undefined' &&
        typeof agAges !== 'undefined' && typeof agAvgGlucoses !== 'undefined') {

        var averageGlucoseByAgeOptions = {
            series: [{
                name: "Ortalama Glikoz",
                data: agAvgGlucoses
            }],
            chart: {
                type: 'area',
                height: 250,
                zoom: {
                    enabled: false
                },
                toolbar: {
                    show: false
                }
            },
            dataLabels: {
                enabled: false
            },
            stroke: {
                curve: 'smooth',
                width: 3
            },
            xaxis: {
                categories: agAges,
                labels: {
                    formatter: function (value, timestamp, opts_or_index_or_options) {
                        const currentAgeString = value;
                        const currentAge = parseInt(currentAgeString, 10);

                        if (isNaN(currentAge)) {
                            return '';
                        }

                        if (currentAge % 10 === 0) {
                            return currentAge.toString();
                        }

                        return '';
                    }
                },
                tickPlacement: 'on',
            },
            yaxis: {
                title: {
                    text: 'Ortalama Glikoz (mg/dL)'
                },
                labels: {
                    formatter: function (value) {
                        return parseFloat(value).toFixed(1);
                    }
                }
            },
            tooltip: {
                y: {
                    formatter: function (val) {
                        return parseFloat(val).toFixed(1) + " mg/dL";
                    }
                },
                x: {
                    formatter: function (val, { series, seriesIndex, dataPointIndex, w }) {
                        if (agAges && agAges[dataPointIndex] !== undefined) {
                            return "Yaş: " + agAges[dataPointIndex];
                        }
                        if (w && w.globals && w.globals.initialConfig && w.globals.initialConfig.xaxis && w.globals.initialConfig.xaxis.categories && w.globals.initialConfig.xaxis.categories[dataPointIndex] !== undefined) {
                            return "Yaş: " + w.globals.initialConfig.xaxis.categories[dataPointIndex];
                        }
                        return "Yaş: " + val;
                    }
                }
            },
            grid: {
                show: true,
                borderColor: '#f4f4f4'
            },
            noData: {
                text: 'Gösterilecek veri bulunamadı.',
                align: 'center',
                verticalAlign: 'middle',
                offsetX: 0,
                offsetY: 0,
                style: {
                    color: undefined,
                    fontSize: '14px',
                    fontFamily: undefined
                }
            }
        };

        var glucoseChart = new ApexCharts(document.querySelector("#glucose-average-by-age-chart"), averageGlucoseByAgeOptions);
        glucoseChart.render();

    } else {
        console.error("Glucose Average By Age Chart: ApexCharts kütüphanesi yüklenmemiş, ilgili HTML elemanı bulunamadı veya gerekli veri dizileri (averageGlucoseByAgeAges, averageGlucoseByAgeAverageGlucoses) tanımsız.");
    }



    // Body Mass Index Chart
    // --------------------------------------------------------------------
    if (document.querySelector("#body-mass-index-chart") && typeof ApexCharts !== 'undefined' &&
        typeof bdCategories !== 'undefined' && typeof bdTotals !== 'undefined') {

        var bmiDistributionOptions = {
            series: bdTotals,
            chart: {
                type: 'pie',
                height: 239,
            },
            labels: bdCategories,
            colors: ['#8c57ff', '#8a8d93', '#56ca00', '#ff4c51', '#ffb400', '#16b1ff'],
            legend: {
                position: 'bottom',
                itemMargin: { horizontal: 7.5 },
                offsetY: 20,
            },
            dataLabels: {
                enabled: true,
                dropShadow: {
                    enabled: true,
                }
            }
        };

        var chart = new ApexCharts(document.querySelector("#body-mass-index-chart"), bmiDistributionOptions);
        chart.render();

    } else {
        console.error("BMI Chart: ApexCharts kütüphanesi yüklenmemiş, #body-mass-index-chart elemanı bulunamadı veya gerekli veri dizileri (bmiCategories, bmiTotals) tanımsız.");
    }



    // Diabetes Risk Percentage And Scaled Target Chart
    // --------------------------------------------------------------------
    if (document.querySelector("#diabetes-risk-percentage-and-scaled-target-chart") && typeof ApexCharts !== 'undefined' &&
        typeof rpAvgScore !== 'undefined' && typeof rpCategory !== 'undefined') {

        const scoreToShow = parseFloat(rpAvgScore / 200) * 100;

        var radialBarOptions = {
            series: [scoreToShow],
            chart: {
                type: 'radialBar',
                offsetY: -5,
                sparkline: {
                    enabled: true
                }
            },
            plotOptions: {
                radialBar: {
                    startAngle: -90,
                    endAngle: 90,
                    hollow: {
                        margin: 10,
                        size: '60%',
                    },
                    track: {
                        background: "#e7e7e7",
                        strokeWidth: '97%',
                        margin: 5,
                        dropShadow: {
                            enabled: true,
                            top: 2,
                            left: 0,
                            color: '#bbb',
                            opacity: 0.5,
                            blur: 2
                        }
                    },
                    dataLabels: {
                        name: {
                            show: true,
                            offsetY: 55,
                        },
                        value: {
                            show: true,
                            offsetY: -10,
                            fontSize: '20px',
                            color: '#111',
                            formatter: function (val) {
                                return parseFloat(val).toFixed(1) + "%";
                            }
                        }
                    }
                }
            },
            colors: ['#56ca00'],
            stroke: {
                lineCap: 'round'
            },
            grid: {
                padding: {
                    top: -10,
                    // bottom: -15
                }
            },
            labels: [rpCategory],
        };

        var radialBarChart = new ApexCharts(document.querySelector("#diabetes-risk-percentage-and-scaled-target-chart"), radialBarOptions);
        radialBarChart.render();

    } else {
        console.error("RadialBar Chart: ApexCharts kütüphanesi yüklenmemiş, ilgili HTML elemanı bulunamadı veya gerekli veri değişkenleri (rpAvgScore, rpCategory) tanımsız.");
    }



    // Blood Pressure By Age and BMI Table
    // --------------------------------------------------------------------
    if (document.querySelector("#blood-pressure-table") && typeof bpData !== 'undefined') {

        const bmiOrder = ["Zayıf", "Sağlıklı", "Şişman", "Obez", "Aşırı Obez", "Toplam"];
        const ageOrder = ["Genç", "Orta Yaş", "Yaşlı", "Toplam"];

        function transformDataForPivotTable(rawData, ageOrderList, bmiOrderList) {
            const pivotData = {};

            rawData.forEach(item => {
                const ageCat = item.AgeCategory;
                const bmiCat = item.BMICategory;

                if (!pivotData[ageCat]) {
                    pivotData[ageCat] = { "Kategori": ageCat };
                }
                const pressureValue = parseFloat(item.AvgBloodPressure);
                pivotData[ageCat][bmiCat] = isNaN(pressureValue) ? "-" : pressureValue;
            });

            const tableBodyData = ageOrderList.filter(ageCat => ageCat !== 'Toplam').map(ageCat => {
                const row = { "Kategori": ageCat };
                const ageRowData = pivotData[ageCat] || {};
                bmiOrderList.forEach(bmiCat => {
                    row[bmiCat] = ageRowData[bmiCat] !== undefined ? ageRowData[bmiCat] : "-";
                });
                return row;
            });

            const tableFootDataRow = { "Kategori": "Toplam" };
            const totalAgeCategoryKey = "Toplam";

            if (pivotData[totalAgeCategoryKey]) {
                const totalRowData = pivotData[totalAgeCategoryKey];
                bmiOrderList.forEach(bmiCat => {
                    tableFootDataRow[bmiCat] = totalRowData[bmiCat] !== undefined ? totalRowData[bmiCat] : "-";
                });
            } else {
                bmiOrderList.forEach(bmiCat => {
                    tableFootDataRow[bmiCat] = "-";
                });
            }
            return { body: tableBodyData, foot: [tableFootDataRow] };
        }

        const { body: processedTableBodyData, foot: processedTableFootData } = transformDataForPivotTable(bpData, ageOrder, bmiOrder);

        const dataTableColumns = [
            {
                data: 'Kategori',
                title: 'Kategori',
                className: 'fw-bold text-start'
            }
        ];
        bmiOrder.forEach(bmiCat => {
            dataTableColumns.push({
                data: bmiCat,
                title: bmiCat,
                className: 'text-center',
                render: function (data, type, row) {
                    if ((type === 'display' || type === 'sort' || type === 'filter') && typeof data === 'number') {
                        return data.toFixed(2);
                    }
                    return data;
                }
            });
        });

        const bpTableInstance = $('#blood-pressure-table').DataTable({
            data: processedTableBodyData,
            columns: dataTableColumns,
            responsive: false,
            paging: false,
            searching: false,
            info: false,
            ordering: false,
            autoWidth: false,
            language: {
                "emptyTable": "Gösterilecek veri yok",
                "zeroRecords": "Eşleşen kayıt bulunamadı"
            },
            drawCallback: function (settings) {
                const api = this.api();
                const tfoot = $(api.table().footer());
                tfoot.empty();
                if (processedTableFootData && processedTableFootData.length > 0) {
                    const footRowData = processedTableFootData[0];
                    let $tr = $('<tr></tr>').addClass('fw-bold');
                    $tr.append($('<td></td>').text(footRowData['Kategori']).addClass('text-start'));
                    bmiOrder.forEach(bmiCat => {
                        let cellData = footRowData[bmiCat];
                        if (typeof cellData === 'number') {
                            cellData = cellData.toFixed(2);
                        }
                        $tr.append($('<td></td>').text(cellData).addClass('text-center'));
                    });
                    tfoot.append($tr);
                }
            }
        });

    } else {
        console.error("Blood Pressure Table: Gerekli HTML elemanı (#blood-pressure-table) veya veri (bpData) bulunamadı.");
    }



    // Blood Pressure By Age Chart
    // --------------------------------------------------------------------
    if (document.querySelector("#blood-pressure-by-age-chart") && typeof ApexCharts !== 'undefined' &&
        typeof bpAgeStart !== 'undefined' && typeof bpAvgBloodPressure !== 'undefined') {

        var bloodPressureByAgeOptions = {
            series: [{
                name: "Ort. Kan Basıncı",
                data: bpAvgBloodPressure
            }],
            chart: {
                type: 'bar',
                height: 250,
                offsetY: -10,
                toolbar: {
                    show: false
                }
            },
            plotOptions: {
                bar: {
                    borderRadius: 4,
                    borderRadiusApplication: 'end',
                    horizontal: true,
                    // barHeight: '70%'
                }
            },
            colors: ['#16b1ff'],
            dataLabels: {
                enabled: false,
            },
            xaxis: {
                categories: bpAgeStart,
                title: {
                    text: 'Kan Basıncı (mmHg)'
                }
            },
            yaxis: {
                title: {
                    text: 'Yaş Grubu'
                },
                labels: {
                    formatter: function (val) {
                        const numVal = parseFloat(val);
                        return Number.isFinite(numVal) ? numVal.toFixed(0) : val;
                    }
                }
            },
            tooltip: {
                y: {
                    formatter: function (val) {
                        return parseFloat(val).toFixed(2) + " mmHg";
                    }
                },
                x: {
                    formatter: function (value, { series, seriesIndex, dataPointIndex, w }) {
                        return "Yaş: " + w.globals.labels[dataPointIndex];
                    }
                }
            },
            grid: {
                show: false,
                borderColor: '#e0e0e0'
            },
            noData: {
                text: 'Yaşa göre kan basıncı verisi bulunamadı.',
                align: 'center',
                verticalAlign: 'middle'
            }
        };

        var bpByAgeChart = new ApexCharts(document.querySelector("#blood-pressure-by-age-chart"), bloodPressureByAgeOptions);
        bpByAgeChart.render();

    } else {
        console.error("Blood Pressure by Age Chart: ApexCharts kütüphanesi yüklenmemiş, ilgili HTML elemanı bulunamadı veya gerekli veri dizileri (bpAgeCategories, bpAverageValues) tanımsız.");
    }



    // Glucose BMI Risk Target Chart
    // --------------------------------------------------------------------
    if (document.querySelector("#glucose-bmi-risk-target-chart") && typeof ApexCharts !== 'undefined' &&
        typeof gbrtData !== 'undefined') {

        const riskCategoriesOrder = ['Düşük', 'Orta', 'Yüksek'];
        const categoryColors = {
            'Düşük': '#56ca00',
            'Orta': '#ffb400',
            'Yüksek': '#ff4c51'
        };

        const seriesDataGrouped = {};
        riskCategoriesOrder.forEach(category => {
            seriesDataGrouped[category] = { name: category, data: [] };
        });

        // Dinamik min/max için tüm BMI değerlerini topla
        let allBmiValues = [];

        if (gbrtData.length > 0) {
            gbrtData.forEach(item => {
                if (item.BMI !== null && item.BMI !== undefined && item.BMI > 0) { // Geçerli BMI değerlerini al
                    allBmiValues.push(item.BMI);
                }
                if (seriesDataGrouped[item.RiskCategory]) {
                    seriesDataGrouped[item.RiskCategory].data.push([item.BMI, item.Glucose]);
                }
            });
        }

        const finalSeries = riskCategoriesOrder.map(category => seriesDataGrouped[category]);
        const chartColors = riskCategoriesOrder.map(category => categoryColors[category]);

        let xaxisMin = 10;
        let xaxisMax = 100;
        let xaxisTickAmount = 5;

        if (allBmiValues.length > 0) {
            const dataMinBmi = Math.min(...allBmiValues);
            const dataMaxBmi = Math.max(...allBmiValues);

            xaxisMin = Math.max(0, Math.floor(dataMinBmi / 10) * 10);
            xaxisMax = Math.ceil(dataMaxBmi / 10) * 10;

            if (xaxisMin === xaxisMax) {
                xaxisMin = Math.max(0, xaxisMin - 10);
                xaxisMax = xaxisMax + 10;
            }
            if (xaxisMin === 0 && xaxisMax === 0 && dataMaxBmi > 0) {
                xaxisMax = 10;
            } else if (xaxisMin === xaxisMax && xaxisMin === 0) {
                xaxisMin = 0;
                xaxisMax = 60;
            }

            const range = xaxisMax - xaxisMin;

            if (range > 0) {
                xaxisTickAmount = Math.max(1, Math.floor(range / 10));
            } else {
                xaxisTickAmount = 1;
                if (xaxisMax < 10 && dataMaxBmi > 0) xaxisMax = Math.ceil(dataMaxBmi / 5) * 5 + 5;
                else if (xaxisMax < 10) xaxisMax = 10;
            }

            xaxisTickAmount = Math.min(xaxisTickAmount, 10);

        } else {
            xaxisMin = 0;
            xaxisMax = 50;
            xaxisTickAmount = 5;
        }


        var multiScatterOptions = {
            series: finalSeries,
            chart: {
                type: 'scatter',
                height: 400,
                zoom: {
                    enabled: false
                },
                toolbar: {
                    show: false
                }
            },
            colors: chartColors,
            xaxis: {
                type: 'numeric',
                title: {
                    text: 'Vücut Kitle İndeksi (BMI)'
                },
                min: xaxisMin,
                max: xaxisMax,
                tickAmount: xaxisTickAmount,
                labels: {
                    formatter: function (val) {
                        if (val === null || val === undefined) return '';
                        const numVal = parseFloat(val);
                        // Math.round ile küçük ondalık farklarını tolere et
                        // ve sadece 10'un tam katı olan veya min/max değerine denk gelen tikleri göster
                        const roundedVal = Math.round(numVal);
                        if (roundedVal % 10 === 0 || roundedVal === Math.round(xaxisMin) || roundedVal === Math.round(xaxisMax)) {
                            return roundedVal.toFixed(0);
                        }
                        return '';
                    }
                }
            },
            yaxis: {
                type: 'numeric',
                title: {
                    text: 'Glikoz Düzeyi (mg/dL)'
                },
                labels: {
                    formatter: function (val) {
                        return val !== null && val !== undefined ? parseFloat(val).toFixed(0) : '';
                    }
                }
                // Y ekseni için de benzer dinamik min/max/tickAmount eklenebilir
            },
            markers: {
                size: 5,
                hover: {
                    sizeOffset: 2
                }
            },
            legend: {
                show: true,
                position: 'top',
                horizontalAlign: 'center',
                //markers: { width: 12, height: 12, radius: 12 },
                itemMargin: { horizontal: 10, vertical: 10 }
            },
            tooltip: {
                intersect: false,
                shared: false,
                x: {
                    formatter: function (val, { series, seriesIndex, dataPointIndex, w }) {
                        const originalBmi = w.globals.seriesX[seriesIndex] && w.globals.seriesX[seriesIndex][dataPointIndex] !== undefined
                            ? w.globals.seriesX[seriesIndex][dataPointIndex]
                            : null;
                        return "Vücut Kitle İndeksi: " + (originalBmi !== null ? parseFloat(originalBmi).toFixed(1) : 'N/A');
                    }
                },
                y: {
                    formatter: function (val) {
                        return (val !== null && val !== undefined ? parseFloat(val).toFixed(0) : 'N/A') + " mg/dL";
                    },
                    title: {
                        formatter: function (seriesName) {
                            return seriesName + " Risk - Glikoz:";
                        }
                    }
                },
            },
            grid: {
                show: true,
                borderColor: '#f4f4f4'
            },
            noData: {
                text: 'Analiz için gösterilecek veri noktası bulunamadı.',
                align: 'center',
                verticalAlign: 'middle'
            }
        };

        var multiScatterChart = new ApexCharts(document.querySelector("#glucose-bmi-risk-target-chart"), multiScatterOptions);
        multiScatterChart.render();

    } else {
        console.error("Multi-Series Scatter Plot: Gerekli HTML elemanı, ApexCharts veya veri bulunamadı.");
    }




    // Custom Range Slider with Pips (noUiSlider)
    // --------------------------------------------------------------------
    document.addEventListener("DOMContentLoaded", function () {
        const slider = document.getElementById("slider-combined-options");

        if (slider) {
            noUiSlider.create(slider, {
                start: [20, 80],
                behaviour: "drag-tap",
                connect: true,
                range: {
                    min: 20,
                    max: 80
                },
                tooltips: true,
                pips: false,
                step: 1,
            });
        }
    });
})();