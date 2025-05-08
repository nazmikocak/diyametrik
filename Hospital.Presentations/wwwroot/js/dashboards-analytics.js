/**
 * Dashboard Analytics
 */

'use strict';

(function () {
    let cardColor, labelColor, borderColor, chartBgColor, bodyColor;

    cardColor = config.colors.cardColor;
    labelColor = config.colors.textMuted;
    borderColor = config.colors.borderColor;
    chartBgColor = config.colors.chartBgColor;
    bodyColor = config.colors.bodyColor;


    // Risk Of Developing Diabetes Chart
    // --------------------------------------------------------------------


    // Glucose Average By Age Chart
    // --------------------------------------------------------------------


    // Body Mass Index Chart
    // --------------------------------------------------------------------


    // Diabetes Risk Percentage And Scaled Target Chart
    // --------------------------------------------------------------------


    // Blood Pressure By Age and BMI Chart
    // --------------------------------------------------------------------


    // Blood Pressure By Age Chart
    // --------------------------------------------------------------------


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