var slotSelect = $('#TimeSlotId');
var lastRequest = 0;

async function loadSlots() {
    var serviceId = $('#ServiceId').val();
    var date = $('#Date').val();
    if (!serviceId || !date) {
        return;
    }

    lastRequest++;
    var requestNumber = lastRequest;
    var selected = slotSelect.val() || slotSelect.data('selected');
    var url = slotSelect.data('url') + '?serviceId=' + serviceId + '&date=' + date + '&reservationId=' + $('#Id').val();
    var slots = [];
    var message = 'Wybierz godzinę';

    try {
        var response = await fetch(url);
        slots = await response.json();
        if (slots.length == 0) {
            message = 'Brak wolnych godzin w tym dniu';
        }
    } catch (error) {
        message = 'Nie udało się pobrać godzin';
    }

    if (requestNumber != lastRequest) {
        return;
    }

    slotSelect.empty();
    slotSelect.append(new Option(message, ''));
    slots.forEach(function (slot) {
        var text = slot.start + ' (odbiór około ' + slot.end + ')';
        slotSelect.append(new Option(text, slot.id, false, slot.id == selected));
    });
}

$('#ServiceId, #Date').on('change', loadSlots);
slotSelect.on('change', function () {
    slotSelect.valid();
});
loadSlots();
