import { joinClassNames, type CalendarOptions } from "@fullcalendar/react";

// FullCalendar 7 has no stable class names to target from CSS: its look is set through these
// options. No stock theme plugin is registered, so everything visible is defined here.

const lineClass = "border-gray-200 dark:border-gray-800";

// Prev/next are square icon buttons; the view switcher is a segmented control.
const isViewButton = (name: string) => name.startsWith("dayGrid") || name.startsWith("timeGrid");

const arrowIcon = (path: string) => (
  <svg className="rtl:-scale-x-100" width="25" height="24" viewBox="0 0 25 24" fill="none" aria-hidden="true">
    <path d={path} stroke="currentColor" strokeWidth="1.5" strokeLinecap="round" strokeLinejoin="round" />
  </svg>
);

/** Today is marked by a rounded box inset from the cell edges. */
const todayBoxClass =
  "before:pointer-events-none before:absolute before:inset-2 before:rounded-sm before:bg-gray-100 before:content-[''] dark:before:bg-white/[0.03]";

export const navigationButtons = {
  prev: { iconContent: () => arrowIcon("M16.0068 6L9.75684 12.25L16.0068 18.5") },
  next: { iconContent: () => arrowIcon("M9.50684 19L15.7568 12.75L9.50684 6.5") },
  dayGridMonth: { text: "month" },
  timeGridWeek: { text: "week" },
  timeGridDay: { text: "day" },
} satisfies CalendarOptions["buttons"];

export const calendarTheme = {
  height: "100vh",

  // Toolbar
  toolbarClass: "mb-6 flex flex-col items-center justify-between gap-4 px-6 pt-6 sm:flex-row",
  toolbarSectionClass: ({ name }) =>
    joinClassNames(
      "flex items-center",
      name === "end" ? "rounded-lg bg-gray-100 p-0.5 dark:bg-gray-900" : "gap-3",
    ),
  toolbarTitleClass: "text-lg font-medium text-gray-800 dark:text-white/90",
  buttonGroupClass: "flex items-center gap-2",
  buttonClass: ({ name, isSelected, isIconOnly }) =>
    joinClassNames(
      "flex items-center justify-center text-sm font-medium",
      isIconOnly &&
        "h-10 w-10 rounded-lg border border-gray-200 text-gray-700 hover:bg-gray-50 dark:border-gray-800 dark:text-gray-400 dark:hover:bg-gray-900",
      isViewButton(name) && "rounded-md px-5 py-2",
      isViewButton(name) &&
        (isSelected
          ? "bg-white text-gray-900 dark:bg-gray-800 dark:text-white"
          : "text-gray-500 hover:text-gray-700 dark:text-gray-400"),
      name === "addEventButton" && "rounded-lg bg-brand-500 px-4 py-2.5 text-white hover:bg-brand-600",
    ),

  // Grid shared by all views
  tableHeaderClass: `border-t bg-gray-50 dark:bg-gray-900 ${lineClass}`,
  dayHeaderAlign: "start",
  dayHeaderClass: "border border-transparent",
  dayHeaderInnerClass: "px-5 py-4 text-sm font-medium uppercase text-gray-400",
  dayHeaderDividerClass: `border-b ${lineClass}`,
  dayRowClass: `border ${lineClass}`,
  dayCellClass: ({ isToday }) => joinClassNames("border", lineClass, isToday && todayBoxClass),
  highlightClass: "bg-[rgb(188_232_241/0.3)]",

  // Events: renderEventContent draws the event itself, so only its position is set here.
  rowEventClass: ({ isStart, isEnd }) =>
    joinClassNames("mt-px", isStart ? "ms-5" : "ms-2", isEnd ? "me-2.5" : "me-2"),
  columnEventClass: "mx-0.5 mb-px",

  // Time grid
  allDayText: "all-day",
  allDayHeaderClass: "items-center",
  allDayHeaderInnerClass: "px-1 text-sm font-medium text-gray-500 dark:text-gray-400",
  allDayDividerClass: `border-b-2 ${lineClass}`,
  dayLaneClass: ({ isToday }) =>
    joinClassNames("border", lineClass, isToday && "bg-[rgb(255_220_40/0.15)]"),
  slotLaneClass: ({ isMinor }) => joinClassNames("border", lineClass, isMinor && "border-dotted"),
  slotHeaderClass: ({ isMinor }) => joinClassNames("border", lineClass, isMinor && "border-dotted"),
  slotHeaderInnerClass: "px-3 py-1 text-start text-sm font-medium text-gray-500 dark:text-gray-400",
  slotHeaderDividerClass: ({ inTableHeader }) =>
    joinClassNames("border-e", inTableHeader ? "border-transparent" : lineClass),
  fillerClass: `border ${lineClass}`,

  views: {
    dayGridMonth: {
      // Scroll sideways on narrow screens instead of squeezing event titles away.
      viewClass: "relative overflow-x-auto custom-scrollbar",
      tableHeaderClass: "w-[max(100%,718px)]",
      tableBodyClass: "w-[max(100%,718px)]",
      dayCellTopClass: "px-2 pt-2",
      dayCellTopInnerClass: ({ isOther }) =>
        joinClassNames(
          "p-3 text-sm font-medium",
          isOther ? "text-gray-400 dark:text-white/30" : "text-gray-700 dark:text-gray-400",
        ),
      dayCellBottomClass: "min-h-2",
    },
    timeGrid: {
      dayCellTopClass: "min-h-2",
      dayCellBottomClass: "min-h-6",
    },
    timeGridWeek: {
      titleFormat: { year: "numeric", month: "short", day: "numeric" },
      dayHeaderFormat: { weekday: "short", month: "numeric", day: "numeric", omitCommas: true },
    },
    timeGridDay: {
      dayHeaderFormat: { weekday: "long" },
    },
  },
} satisfies CalendarOptions;
