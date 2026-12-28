$.validator.methods.number = function (value, element) {
    return this.optional(element) || !isNaN(value.replace(',', '.'));
};

$.validator.methods.range = function (value, element, param) {
    var number = Number(value.replace(',', '.'));
    return this.optional(element) || (number >= param[0] && number <= param[1]);
};

$('#Price').on('change', function () {
    $(this).val($(this).val().replace('.', ','));
});
