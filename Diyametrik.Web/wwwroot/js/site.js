// Loaded by every page; binds the shared components.

import { initChartCards } from './chart.js';
import { initDates } from './date.js';
import { initFilters } from './filter.js';
import { initLayout } from './layout.js';
import { initModals } from './modal.js';
import { initNavigation } from './navigation.js';
import { initPopups } from './popup.js';
import { initPrint } from './print.js';
import { initRanges } from './range.js';
import { initSelects } from './select.js';
import { initShare } from './share.js';
import { initSideMenu } from './side-menu.js';
import { initSound } from './sound.js';
import { initTheme } from './theme.js';
import { initToasts } from './toast.js';
import { initTooltips } from './tooltip.js';
import { initSubmitButtons, initValidation } from './validation.js';

initTheme();
initSound();
initValidation();
initModals();
initPopups();
initSelects();
initDates();
initFilters();
initRanges();
initTooltips();
initToasts();
initShare();
initPrint();
initChartCards();
initSideMenu();
initLayout();
initSubmitButtons();
initNavigation();
