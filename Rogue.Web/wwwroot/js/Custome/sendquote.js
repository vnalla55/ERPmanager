$(document).ready(function () {

    $(document).on("submit", "#formSendQuote", function (e) {
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200 && res.Data != null) {
                    location.href = "/Project/Index";
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

});