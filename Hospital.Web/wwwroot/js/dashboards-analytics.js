/**
 * Dashboard Analytics with AJAX Filtering
 */


'useASTRICT';


$(function () { 

    let riskSegmentationChartInstance = null;
    let glucoseAverageByAgeChartInstance = null;
    let bmiDistributionChartInstance = null;
    let radialBarChartInstance = null;
    let bpTableInstance = null;
    let bloodPressureByAgeChartInstance = null;
    let multiScatterChartInstance = null;
    let noUiSliderInstance = null;
    let debounceTimer;
    let initialLoadComplete = false;




    // ========================================== FİLTRE ELEMANLARI VE EVENTLER ========================================== //



    const sliderElement = document.getElementById("slider-combined-options");
    const sliderMinValDisplay = document.getElementById('slider-min-val-display');
    const sliderMaxValDisplay = document.getElementById('slider-max-val-display');

    const ageDropdownEl = document.getElementById('age-category-dropdown');
    const bmiDropdownEl = document.getElementById('bmi-category-dropdown');
    const genderDropdownEl = document.getElementById('gender-dropdown');
    const clearFiltersBtn = document.getElementById('clear-filters-btn');

    const ageFilterButton = document.getElementById('age-filter-button');
    const bmiFilterButton = document.getElementById('bmi-filter-button');
    const genderFilterButton = document.getElementById('gender-filter-button');



    // Slider Combined Options
    // --------------------------------------------------------------------
    let defaultSliderMin = 0;
    let defaultSliderMax = 20;

    if (sliderElement) {
        let sliderStartMin = defaultSliderMin;
        let sliderStartMax = defaultSliderMax;
        let sliderRangeMin = defaultSliderMin;
        let sliderRangeMax = defaultSliderMax;

        if (typeof pregnancyRange !== 'undefined' && pregnancyRange) {
            sliderStartMin = pregnancyRange.MinPregnancies;
            sliderStartMax = pregnancyRange.MaxPregnancies;
            sliderRangeMin = pregnancyRange.MinPregnancies;
            sliderRangeMax = pregnancyRange.MaxPregnancies;

            if (sliderRangeMin === sliderRangeMax) {
                sliderRangeMin = Math.max(0, sliderRangeMin - 1);
                sliderRangeMax = sliderRangeMax + 1;

                sliderStartMin = sliderRangeMin;
                sliderStartMax = sliderRangeMax;
            }

            sliderStartMin = Math.max(sliderRangeMin, sliderStartMin);
            sliderStartMax = Math.min(sliderRangeMax, sliderStartMax);
            if (sliderStartMin > sliderStartMax) {
                sliderStartMin = sliderRangeMin;
                sliderStartMax = sliderRangeMax;
            }
        }


        noUiSliderInstance = noUiSlider.create(sliderElement, {
            start: [sliderStartMin, sliderStartMax],
            behaviour: "drag-tap",
            connect: true,
            range: {
                min: sliderRangeMin,
                max: sliderRangeMax
            },
            tooltips: [true, true],
            format: {
                to: function (value) { return parseInt(value); },
                from: function (value) { return parseInt(value); }
            },
            step: 1,
        });

        noUiSliderInstance.on('update', function (values, handle) {
            const minVal = parseInt(values[0]);
            const maxVal = parseInt(values[1]);
            if (sliderMinValDisplay) sliderMinValDisplay.textContent = minVal;
            if (sliderMaxValDisplay) sliderMaxValDisplay.textContent = maxVal;

            if (initialLoadComplete) {
                debouncedFetchAndRefreshDashboard();
            }
        });

        if (sliderMinValDisplay) sliderMinValDisplay.textContent = sliderStartMin;
        if (sliderMaxValDisplay) sliderMaxValDisplay.textContent = sliderStartMax;
    }



    // Dropdown Filter Buttons
    // --------------------------------------------------------------------
    function setupDropdown(dropdownElement, buttonElement, defaultButtonText) {
        if (dropdownElement && buttonElement) {
            dropdownElement.addEventListener('click', function (e) {
                if (e.target.classList.contains('dropdown-item')) {
                    e.preventDefault();
                    const selectedValue = e.target.dataset.value;
                    const selectedText = e.target.textContent;
                    buttonElement.textContent = selectedValue === "" ? defaultButtonText : selectedText;
                    buttonElement.dataset.selectedValue = selectedValue;
                    if (initialLoadComplete) {
                        debouncedFetchAndRefreshDashboard();
                    }
                }
            });
        }
    }

    setupDropdown(ageDropdownEl, ageFilterButton, "Yaş");
    setupDropdown(bmiDropdownEl, bmiFilterButton, "Vücut Kitle İndeksi");
    setupDropdown(genderDropdownEl, genderFilterButton, "Cinsiyet");



    // Clear Filters Button
    // --------------------------------------------------------------------
    if (clearFiltersBtn) {
        clearFiltersBtn.addEventListener('click', function (e) {
            e.preventDefault();
            if (noUiSliderInstance) {
                let clearMin = defaultSliderMin;
                let clearMax = defaultSliderMax;
                if (typeof pregnancyRange !== 'undefined' && pregnancyRange) {
                    clearMin = pregnancyRange.MinPregnancies;
                    clearMax = pregnancyRange.MaxPregnancies;
                    if (clearMin === clearMax) {
                        clearMin = Math.max(0, clearMin - 1);
                        clearMax = clearMax + 1;
                    }
                }
                noUiSliderInstance.set([clearMin, clearMax]);
            }
            if (ageFilterButton) { ageFilterButton.textContent = "Yaş"; ageFilterButton.dataset.selectedValue = ""; }
            if (bmiFilterButton) { bmiFilterButton.textContent = "Vücut Kitle İndeksi"; bmiFilterButton.dataset.selectedValue = ""; }
            if (genderFilterButton) { genderFilterButton.textContent = "Cinsiyet"; genderFilterButton.dataset.selectedValue = ""; }
            fetchAndRefreshDashboard(true);
        });
    }



    // 
    // --------------------------------------------------------------------
    function debouncedFetchAndRefreshDashboard() {
        clearTimeout(debounceTimer);
        debounceTimer = setTimeout(() => {
            fetchAndRefreshDashboard();
        }, 150 );
    }



    // 
    // --------------------------------------------------------------------
    async function fetchAndRefreshDashboard(isClearing = false) {
        const filters = isClearing ? null : getCurrentFilters();

        try {
            const response = await fetch('/Diabetes/Filter', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(filters)
            });

            if (!response.ok) {
                const errorData = await response.json().catch(() => ({ message: response.statusText }));
                console.error('Filtreleme hatası:', response.status, errorData.message);
                alert('Veri güncellenirken bir hata oluştu: ' + (errorData.message || response.statusText));

                return;
            }

            const newDashboardData = await response.json();

            updateDashboardUI(newDashboardData);


        } catch (error) {
            console.error('AJAX isteği sırasında bir hata oluştu:', error);
            alert('Ağ hatası veya sunucuya ulaşılamıyor.');
        }
    }



    // 
    // --------------------------------------------------------------------
    function getCurrentFilters() {
        let minPreg, maxPreg;

        if (noUiSliderInstance) {
            const sliderValues = noUiSliderInstance.get();
            minPreg = parseInt(sliderValues[0]);
            maxPreg = parseInt(sliderValues[1]);
        }

        let currentSliderRangeMin = defaultSliderMin;
        let currentSliderRangeMax = defaultSliderMax;

        if (typeof pregnancyRange !== 'undefined' && pregnancyRange) {
            currentSliderRangeMin = pregnancyRange.MinPregnancies;
            currentSliderRangeMax = pregnancyRange.MaxPregnancies;
            if (currentSliderRangeMin === currentSliderRangeMax) {
                currentSliderRangeMin = Math.max(0, currentSliderRangeMin - 1);
                currentSliderRangeMax = currentSliderRangeMax + 1;
            }
        }

        return {
            MinPregnancies: (minPreg !== undefined && minPreg > currentSliderRangeMin) ? minPreg : null,
            MaxPregnancies: (maxPreg !== undefined && maxPreg < currentSliderRangeMax) ? maxPreg : null,
            ageCategory: ageFilterButton ? (ageFilterButton.dataset.selectedValue === "" ? null : ageFilterButton.dataset.selectedValue) : null,
            bmiCategory: bmiFilterButton ? (bmiFilterButton.dataset.selectedValue === "" ? null : bmiFilterButton.dataset.selectedValue) : null,
            genderId: genderFilterButton ? (genderFilterButton.dataset.selectedValue === "" ? null : parseInt(genderFilterButton.dataset.selectedValue)) : null
        };
    }



    // 
    // --------------------------------------------------------------------
    function updateDashboardUI(data) {
        if (!data) {
            console.error("Güncellenecek veri alınamadı.");
            return;
        }


        if (data.generalStatistics) {
            $('#total-diabetes-value').text(data.generalStatistics.totalDiabetes !== null ? data.generalStatistics.totalDiabetes : '-');
            $('#average-bmi-value').text(data.generalStatistics.averageBMI !== null ? data.generalStatistics.averageBMI.toFixed(2) : '-');
            $('#average-glucose-value').text(data.generalStatistics.averageGlucose !== null ? data.generalStatistics.averageGlucose.toFixed(2) : '-');
            $('#average-pregnancies-value').text(data.generalStatistics.averagePregnancies !== null ? data.generalStatistics.averagePregnancies.toFixed(2) : '-');
            $('#average-blood-pressure-value').text(data.generalStatistics.averageBloodPressure !== null ? data.generalStatistics.averageBloodPressure.toFixed(2) : '-');
            $('#average-skin-thickness-value').text(data.generalStatistics.averageSkinThickness !== null ? data.generalStatistics.averageSkinThickness.toFixed(2) : '-');
        }


        if (riskSegmentationChartInstance && data.riskSegmentation) {
            riskSegmentationChartInstance.updateOptions({
                series: data.riskSegmentation.map(x => x.total),
                labels: data.riskSegmentation.map(x => x.segment)
            }, true, true, true);
        } else if (document.querySelector("#risk-of-developing-diabetes-chart") && data.riskSegmentation) {
            initializeRiskSegmentationChart(data.riskSegmentation.map(x => x.segment), data.riskSegmentation.map(x => x.total));
        }


        if (data.averageGlucoseByAge) {
            const newAges = data.averageGlucoseByAge.map(x => x.age);
            const newAvgGlucoses = data.averageGlucoseByAge.map(x => x.avgGlucose);

            if (glucoseAverageByAgeChartInstance) {
                glucoseAverageByAgeChartInstance.updateOptions({
                    series: [{ data: newAvgGlucoses }],
                    xaxis: {
                        categories: newAges,
                        labels: {
                            formatter: function (value) {
                                if (!value && value !== 0) return '';
                                const currentAge = parseInt(value, 10);
                                if (isNaN(currentAge)) return '';
                                return (currentAge % 10 === 0) ? currentAge.toString() : '';
                            }
                        },
                        tickPlacement: 'on'
                    },
                    tooltip: {
                        y: {
                            formatter: function (val) {
                                return val !== null ? parseFloat(val).toFixed(1) + " mg/dL" : '-';
                            }
                        },
                        x: {
                            formatter: function (val, { series, seriesIndex, dataPointIndex, w }) {
                                const currentCategories = (w.config.xaxis && w.config.xaxis.categories) || [];
                                if (currentCategories[dataPointIndex] !== undefined) {
                                    return "Yaş: " + currentCategories[dataPointIndex];
                                }
                                if (typeof agAges !== 'undefined' && agAges && agAges[dataPointIndex] !== undefined) {
                                    return "Yaş: " + agAges[dataPointIndex];
                                }
                                return "Yaş: " + val;
                            }
                        }
                    }
                }, false, true, true);
            } else if (document.querySelector("#glucose-average-by-age-chart")) {
                initializeGlucoseAverageByAgeChart(newAges, newAvgGlucoses);
            }
        }

         
        if (bmiDistributionChartInstance && data.bmiDistribution) {
            bmiDistributionChartInstance.updateOptions({
                series: data.bmiDistribution.map(x => x.total),
                labels: data.bmiDistribution.map(x => x.category)
            }, true, true, true);
        } else if (document.querySelector("#body-mass-index-chart") && data.bmiDistribution) {
            initializeBmiDistributionChart(data.bmiDistribution.map(x => x.category), data.bmiDistribution.map(x => x.total));
        }

         
        if (radialBarChartInstance && data.riskTarget) {
            const scoreToShow = data.riskTarget.avgScore !== null ? parseFloat(data.riskTarget.avgScore / 200) * 100 : 0;
            radialBarChartInstance.updateOptions({
                series: [scoreToShow],
                labels: [data.riskTarget.category || 'N/A']
            }, true, true, true);
        } else if (document.querySelector("#diabetes-risk-percentage-and-scaled-target-chart") && data.riskTarget) {
            initializeRadialBarChart(data.riskTarget.avgScore, data.riskTarget.category);
        }

         
        if (bloodPressureByAgeChartInstance && data.bloodPressureByAge) {
            const parsedAvgBPs = data.bloodPressureByAge.map(x => x.avgBloodPressure !== null ? parseFloat(String(x.avgBloodPressure).replace(',', '.')) : 0);
            bloodPressureByAgeChartInstance.updateOptions({
                series: [{ data: parsedAvgBPs }],
                xaxis: { categories: data.bloodPressureByAge.map(x => x.ageStart) }
            }, false, true, true);
        } else if (document.querySelector("#blood-pressure-by-age-chart") && data.bloodPressureByAge) {
            initializeBloodPressureByAgeChart(data.bloodPressureByAge.map(x => x.ageStart), data.bloodPressureByAge.map(x => x.avgBloodPressure));
        }

         
        if (multiScatterChartInstance && data.glucoseBmiRiskTarget) {
            updateMultiScatterChart(data.glucoseBmiRiskTarget);
        } else if (document.querySelector("#glucose-bmi-risk-target-chart") && data.glucoseBmiRiskTarget) {
            initializeMultiScatterChart(data.glucoseBmiRiskTarget);
        }

         
        if (data.bloodPressureByAgeAndBmi) {
            if (bpTableInstance) {
                const { body: newBodyData, foot: newFootData } = transformBpTableData(data.bloodPressureByAgeAndBmi);
                bpTableInstance.clear().rows.add(newBodyData).draw(false);
                updateBpTableFooter(newFootData);
            } else {
                initializeBpTable(data.bloodPressureByAgeAndBmi);
            }
        }
    }




    // ========================================== GRAFİK VE TABLO BAŞLATMA FONKSİYONLARI ========================================== //



    // Risk Of Developing Diabetes Chart
    // --------------------------------------------------------------------
    function initializeRiskSegmentationChart(segments, totals) {
        if (!document.querySelector("#risk-of-developing-diabetes-chart") || typeof ApexCharts === 'undefined') return;

        const chartEl = document.querySelector("#risk-of-developing-diabetes-chart");

        var options = {
            series: totals && totals.length > 0 ? totals : [1],
            chart: {
                type: 'donut',
                height: 215
            },
            labels: segments && segments.length > 0 ? segments : ['Veri Yok'],
            colors: totals && totals.length > 0 ? ['#6FA3D8', '#3B7A99', '#0D3B66'] : ['#3B7A99'],
            legend: {
                position: 'bottom',
                itemMargin: { horizontal: 7.5 },
                offsetY: 20
            },
            noData: {
                text: 'Filtre için veri bulunamadı.'
            }
        };

        if (riskSegmentationChartInstance) riskSegmentationChartInstance.destroy();

        riskSegmentationChartInstance = new ApexCharts(chartEl, options);
        riskSegmentationChartInstance.render();
    }



    // Glucose Average By Age Chart
    // --------------------------------------------------------------------
    function initializeGlucoseAverageByAgeChart(ages, avgGlucoses) {
        if (!document.querySelector("#glucose-average-by-age-chart") || typeof ApexCharts === 'undefined') return;

        const chartEl = document.querySelector("#glucose-average-by-age-chart");

        var options = {
            series: [{
                name: "Ortalama Glikoz",
                data: avgGlucoses || []
            }],
            chart: {
                type: 'area',
                height: 250,
                zoom: { enabled: false },
                toolbar: { show: false }
            },
            colors: ["#3B7A99"],
            dataLabels: { enabled: false },
            stroke: { curve: 'smooth', width: 3 },
            xaxis: {
                categories: ages || [],
                labels: {
                    formatter: function (value) {
                        if (!value && value !== 0) return '';
                        const currentAge = parseInt(value, 10);
                        if (isNaN(currentAge)) return '';
                        return (currentAge % 10 === 0) ? currentAge.toString() : '';
                    }
                },
                tickPlacement: 'on',
            },
            yaxis: {
                title: { text: 'Ortalama Glikoz (mg/dL)' },
                labels: {
                    formatter: function (value) {
                        return value !== null ? parseFloat(value).toFixed(1) : '-';
                    }
                }
            },
            tooltip: {
                y: {
                    formatter: function (val) {
                        return val !== null ? parseFloat(val).toFixed(1) + " mg/dL" : '-';
                    }
                },
                x: {
                    formatter: function (val, { series, seriesIndex, dataPointIndex, w }) {
                        const currentCategories = ages || [];
                        if (currentCategories[dataPointIndex] !== undefined) {
                            return "Yaş: " + currentCategories[dataPointIndex];
                        }
                        if (w && w.globals && w.globals.initialConfig && w.globals.initialConfig.xaxis && w.globals.initialConfig.xaxis.categories && w.globals.initialConfig.xaxis.categories[dataPointIndex] !== undefined) {
                            return "Yaş: " + w.globals.initialConfig.xaxis.categories[dataPointIndex];
                        }
                        return "Yaş: " + val;
                    }
                }
            },
            grid: { show: true, borderColor: '#f4f4f4' },
            noData: { text: 'Filtre için veri bulunamadı.' }
        };

        if (glucoseAverageByAgeChartInstance) glucoseAverageByAgeChartInstance.destroy();
        glucoseAverageByAgeChartInstance = new ApexCharts(chartEl, options);
        glucoseAverageByAgeChartInstance.render();
    }



    // Body Mass Index Chart
    // --------------------------------------------------------------------
    function initializeBmiDistributionChart(categories, totals) {
        if (!document.querySelector("#body-mass-index-chart") || typeof ApexCharts === 'undefined') return;

        const chartEl = document.querySelector("#body-mass-index-chart");

        var options = {
            series: totals && totals.length > 0 ? totals : [1],
            chart: {
                type: 'pie',
                height: 239
            },
            labels: categories && categories.length > 0 ? categories : ['Veri Yok'],
            colors: totals && totals.length > 1 ? ['#A4C8E1', '#6FA3D8', '#3B7A99', '#1F4E79', '#0D3B66',] : ['#3B7A99'],
            legend: {
                position: 'bottom',
                itemMargin: { horizontal: 7.5 },
                offsetY: 20
            },
            dataLabels: {
                enabled: true,
                dropShadow: {
                    enabled: true
                }
            },
            noData: {
                text: 'Filtre için veri bulunamadı.'
            }
        };

        if (bmiDistributionChartInstance) bmiDistributionChartInstance.destroy();

        bmiDistributionChartInstance = new ApexCharts(chartEl, options);
        bmiDistributionChartInstance.render();
    }



    // Diabetes Risk Percentage And Scaled Target Chart
    // --------------------------------------------------------------------
    function initializeRadialBarChart(avgScore, category) {
        if (!document.querySelector("#diabetes-risk-percentage-and-scaled-target-chart") || typeof ApexCharts === 'undefined') return;

        const chartEl = document.querySelector("#diabetes-risk-percentage-and-scaled-target-chart");

        const scoreToShow = avgScore !== null ? parseFloat(avgScore / 200) * 100 : 0;

        let barColor = '#3B7A99';

        if (category === 'Düşük') {
            barColor = '#6FA3D8'
        } else if (category === 'Orta') {
            barColor = '#3B7A99';
        } else if (category === 'Yüksek') {
            barColor = '#0D3B66';
        }

        var options = {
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
                        size: '60%'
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
                            offsetY: 120,
                            fontSize: '20px',
                            formatter: function (val) {
                                return category || 'N/A'
                            }
                        },
                        value: {
                            show: true,
                            offsetY: 50,
                            fontSize: '32px',
                            color: '#111',
                            formatter: function (val) {
                                return parseFloat(val).toFixed(1) + "%";
                            }
                        }
                    }
                }
            },
            colors: [barColor],
            stroke: {
                lineCap: 'round'
            },
            grid: {
                padding: {
                    top: -10
                }
            },
            labels: [category || 'N/A'],
            noData: {
                text: 'Filtre için veri bulunamadı.'
            }
        };

        if (radialBarChartInstance) radialBarChartInstance.destroy();

        radialBarChartInstance = new ApexCharts(chartEl, options);
        radialBarChartInstance.render();
    }



    // Blood Pressure By Age and BMI Table
    // --------------------------------------------------------------------
    const bpTableBmiOrder = ["Zayıf", "Sağlıklı", "Şişman", "Obez", "Aşırı Obez", "Toplam"];
    const bpTableAgeOrder = ["Genç", "Orta Yaş", "Yaşlı", "Toplam"];

    function transformBpTableData(rawData) {
        const pivotData = {};
        if (!rawData || rawData.length === 0) return { body: [], foot: [] };
        rawData.forEach(item => {
            const ageCat = item.ageCategory;
            const bmiCat = item.bmiCategory;
            if (!pivotData[ageCat]) { pivotData[ageCat] = { "Kategori": ageCat }; }
            const pressureValue = item.avgBloodPressure !== null ? parseFloat(String(item.avgBloodPressure).replace(',', '.')) : null;
            pivotData[ageCat][bmiCat] = pressureValue === null || isNaN(pressureValue) ? "-" : pressureValue;
        });
        const tableBodyData = bpTableAgeOrder.filter(ageCat => ageCat !== 'Toplam').map(ageCat => {
            const row = { "Kategori": ageCat };
            const ageRowData = pivotData[ageCat] || {};
            bpTableBmiOrder.forEach(bmiCat => { row[bmiCat] = ageRowData[bmiCat] !== undefined ? ageRowData[bmiCat] : "-"; });
            return row;
        });
        const tableFootDataRow = { "Kategori": "Toplam" };
        const totalAgeCategoryKey = "Toplam";
        if (pivotData[totalAgeCategoryKey]) {
            const totalRowData = pivotData[totalAgeCategoryKey];
            bpTableBmiOrder.forEach(bmiCat => { tableFootDataRow[bmiCat] = totalRowData[bmiCat] !== undefined ? totalRowData[bmiCat] : "-"; });
        } else { bpTableBmiOrder.forEach(bmiCat => { tableFootDataRow[bmiCat] = "-"; }); }
        return { body: tableBodyData, foot: [tableFootDataRow] };
    }

    function updateBpTableFooter(footData) {
        const tfoot = $('#blood-pressure-table').find('tfoot');
        tfoot.empty();
        if (footData && footData.length > 0) {
            const footRowData = footData[0];
            let $tr = $('<tr></tr>').addClass('fw-bold table-group-divider');
            $tr.append($('<td></td>').text(footRowData['Kategori']).addClass('text-start'));
            bpTableBmiOrder.forEach(bmiCat => {
                let cellData = footRowData[bmiCat];
                if (typeof cellData === 'number') { cellData = cellData.toFixed(2); }
                $tr.append($('<td></td>').text(cellData).addClass('text-center'));
            });
            tfoot.append($tr);
        }
    }

    function initializeBpTable(rawData) {
        if (!document.querySelector("#blood-pressure-table")) return;
        const { body: processedTableBodyData, foot: processedTableFootData } = transformBpTableData(rawData);
        const dataTableColumns = [{ data: 'Kategori', title: 'Kategori', className: 'fw-bold text-start' }];
        bpTableBmiOrder.forEach(bmiCat => {
            dataTableColumns.push({
                data: bmiCat, title: bmiCat, className: 'text-center',
                render: function (data, type) {
                    if ((type === 'display' || type === 'sort' || type === 'filter') && typeof data === 'number') {
                        return data.toFixed(2);
                    } return data;
                }
            });
        });
        if ($.fn.DataTable.isDataTable('#blood-pressure-table')) { // DataTables zaten başlatılmışsa
            bpTableInstance = $('#blood-pressure-table').DataTable();
            bpTableInstance.clear().rows.add(processedTableBodyData).draw(false);
        } else {
            bpTableInstance = $('#blood-pressure-table').DataTable({
                data: processedTableBodyData, columns: dataTableColumns,
                responsive: false, paging: false, searching: false, info: false, ordering: false, autoWidth: false,
                language: { "emptyTable": "Veri yok", "zeroRecords": "Kayıt bulunamadı" },
            });
        }
        updateBpTableFooter(processedTableFootData); // Footer'ı her zaman güncelle
    }



    // Blood Pressure By Age Chart
    // --------------------------------------------------------------------
    function initializeBloodPressureByAgeChart(ageStarts, avgBPs) {
        if (!document.querySelector("#blood-pressure-by-age-chart") || typeof ApexCharts === 'undefined') return;

        const chartEl = document.querySelector("#blood-pressure-by-age-chart");

        const parsedAvgBPs = avgBPs && avgBPs.length > 0 ? avgBPs.map(val => val !== null ? parseFloat(String(val).replace(',', '.')) : 0) : [];

        var options = {
            series: [{
                name: "Ort. Kan Basıncı",
                data: parsedAvgBPs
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
                    horizontal: true
                }
            },
            colors: ['#3B7A99'],
            dataLabels: {
                enabled: false
            },
            xaxis: {
                categories: ageStarts || [],
                title: {
                    text: 'Kan Basıncı (mmHg)'
                },
                // TODO: Sonradan Eklenmiş Kısım
                labels: {
                    formatter: function (val) {
                        return parseFloat(val).toFixed(0);
                    }
                }
            },
            yaxis: {
                title: {
                    text: 'Yaş Grubu'
                },
                // TODO: Değişiklik Yapılmış Kısım
                labels: {
                    formatter: function (val) {
                        const numVal = parseFloat(val);
                        return Number.isFinite(numVal) ? numVal.toFixed(0) + "+" : val;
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
                text: 'Filtre için veri bulunamadı.'
            }
        };

        if (bloodPressureByAgeChartInstance) bloodPressureByAgeChartInstance.destroy();

        bloodPressureByAgeChartInstance = new ApexCharts(chartEl, options);
        bloodPressureByAgeChartInstance.render();
    }

        

    // Glucose BMI Risk Target Chart
    // --------------------------------------------------------------------
    const gbrtRiskCategoriesOrder = ['Düşük', 'Orta', 'Yüksek'];
    const gbrtCategoryColors = { 'Düşük': '#6FA3D8', 'Orta': '#3B7A99', 'Yüksek': '#0D3B66' };

    function prepareGbrtSeriesData(rawData) {
        const seriesDataGrouped = {};
        gbrtRiskCategoriesOrder.forEach(category => { seriesDataGrouped[category] = { name: category, data: [] }; });
        let allBmiValues = [];
        if (rawData && rawData.length > 0) {
            rawData.forEach(item => {
                if (item.bmi !== null && item.bmi !== undefined && item.bmi > 0) { allBmiValues.push(item.bmi); }
                if (seriesDataGrouped[item.riskCategory]) { seriesDataGrouped[item.riskCategory].data.push([item.bmi, item.glucose]); }
            });
        }
        const finalSeries = gbrtRiskCategoriesOrder.map(category => seriesDataGrouped[category]);
        const chartColors = gbrtRiskCategoriesOrder.map(category => gbrtCategoryColors[category]);
        return { finalSeries, chartColors, allBmiValues };
    }

    function calculateGbrtXaxisParams(allBmiValues) {
        let xaxisMin = 10, xaxisMax = 60, xaxisTickAmount = 5;
        if (allBmiValues && allBmiValues.length > 0) {
            const dataMinBmi = Math.min(...allBmiValues);
            const dataMaxBmi = Math.max(...allBmiValues);
            xaxisMin = Math.max(0, Math.floor(dataMinBmi / 10) * 10);
            xaxisMax = Math.ceil(dataMaxBmi / 10) * 10;
            if (xaxisMin === xaxisMax) { xaxisMin = Math.max(0, xaxisMin - 10); xaxisMax += 10; }
            if (xaxisMin === 0 && xaxisMax === 0 && dataMaxBmi > 0) xaxisMax = 10;
            else if (xaxisMin === xaxisMax && xaxisMin === 0) { xaxisMin = 0; xaxisMax = 50; }
            const range = xaxisMax - xaxisMin;
            if (range > 0) xaxisTickAmount = Math.max(1, Math.floor(range / 10));
            else {
                xaxisTickAmount = 1;
                if (xaxisMax < 10 && dataMaxBmi > 0) xaxisMax = Math.ceil(dataMaxBmi / 5) * 5 + 5;
                else if (xaxisMax < 10) xaxisMax = 10;
            }
            xaxisTickAmount = Math.min(xaxisTickAmount, 10);
        } else { xaxisMin = 0; xaxisMax = 50; xaxisTickAmount = 5; }
        return { xaxisMin, xaxisMax, xaxisTickAmount };
    }

    function initializeMultiScatterChart(rawData) {
        if (!document.querySelector("#glucose-bmi-risk-target-chart") || typeof ApexCharts === 'undefined') return;

        const chartEl = document.querySelector("#glucose-bmi-risk-target-chart");

        const { finalSeries, chartColors, allBmiValues } = prepareGbrtSeriesData(rawData);

        const { xaxisMin, xaxisMax, xaxisTickAmount } = calculateGbrtXaxisParams(allBmiValues);

        var options = {
            series: finalSeries,
            chart: {
                type: 'scatter',
                height: 300,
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
                    text: 'Vücut Kitle İndeksi'
                },
                min: xaxisMin,
                max: xaxisMax,
                tickAmount: xaxisTickAmount,
                labels: {
                    formatter: function (val) {
                        if (val === null || val === undefined) return '';
                        const roundedVal = Math.round(parseFloat(val));
                        if (roundedVal % 10 === 0 || roundedVal === Math.round(xaxisMin) || roundedVal === Math.round(xaxisMax)) {
                            return roundedVal.toFixed(0);
                        } return '';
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
                itemMargin: {
                    horizontal: 10,
                    vertical: 10
                }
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
                text: 'Filtre için veri bulunamadı.'
            }
        };

        if (multiScatterChartInstance) multiScatterChartInstance.destroy();

        multiScatterChartInstance = new ApexCharts(chartEl, options);
        multiScatterChartInstance.render();
    }

    function updateMultiScatterChart(rawData) {
        if (multiScatterChartInstance) {
            const { finalSeries, chartColors, allBmiValues } = prepareGbrtSeriesData(rawData);
            const { xaxisMin, xaxisMax, xaxisTickAmount } = calculateGbrtXaxisParams(allBmiValues);

            multiScatterChartInstance.updateOptions({
                series: finalSeries,
                colors: chartColors,
                xaxis: {
                    min: xaxisMin,
                    max: xaxisMax,
                    tickAmount: xaxisTickAmount
                }
            }, false, true, true);
        }

        console.log(rawData);
    }




    // ========================================== SAYFA İLK YÜKLENDİĞİNDE BAŞLATMA ========================================== //

    if (typeof rsSegments !== 'undefined' && rsSegments !== null) initializeRiskSegmentationChart(rsSegments, rsTotals);

    if (typeof agAges !== 'undefined' && agAges !== null) initializeGlucoseAverageByAgeChart(agAges, agAvgGlucoses);

    if (typeof bdCategories !== 'undefined' && bdCategories !== null) initializeBmiDistributionChart(bdCategories, bdTotals);

    if (typeof rpAvgScore !== 'undefined' && rpAvgScore !== null) initializeRadialBarChart(rpAvgScore, rpCategory);

    if (typeof bpData !== 'undefined' && bpData !== null) initializeBpTable(bpData);

    if (typeof bpAgeStart !== 'undefined' && bpAgeStart !== null) initializeBloodPressureByAgeChart(bpAgeStart, bpAvgBloodPressure);

    if (typeof gbrtData !== 'undefined' && gbrtData !== null) initializeMultiScatterChart(gbrtData);

    initialLoadComplete = true;
});