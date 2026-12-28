var formToSend = null;
var confirmModal = new bootstrap.Modal(document.getElementById('confirmModal'));

$('form[data-confirm]').on('submit', function (e) {
    e.preventDefault();
    formToSend = this;
    $('#confirmText').text($(this).data('confirm'));
    confirmModal.show();
});

$('#confirmButton').on('click', function () {
    formToSend.submit();
});
