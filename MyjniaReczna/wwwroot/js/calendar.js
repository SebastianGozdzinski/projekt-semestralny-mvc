var calendarElement = document.getElementById('calendar');

var calendar = new FullCalendar.Calendar(calendarElement, {
    locale: 'pl',
    initialView: 'timeGridWeek',
    allDaySlot: false,
    slotMinTime: '06:00',
    slotMaxTime: '22:00',
    height: 'auto',
    events: calendarElement.dataset.url,
    eventClick: function (info) {
        if (info.event.extendedProps.isFree) {
            $('#deleteId').val(info.event.id);
            $('#deleteForm').trigger('submit');
        }
    }
});

calendar.render();
