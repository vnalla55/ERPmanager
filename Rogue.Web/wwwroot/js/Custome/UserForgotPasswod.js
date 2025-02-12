$(document).on("submit", "#formSetPass", function (e) {
    /*  AddLoader();*/
    SetPasswordValidation();
    e.preventDefault();
    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function () {
            if (!form.valid()) {
                return false;
            }
            else {
                return true;
            }
        },
        success: function (res) {
            if (res.Code == 200) {
                /* RemoveLoader();*/
                window.location.href = "/Home/Index";
                toastr.success(res.Message, "Success");
            } else {
                /*  RemoveLoader();*/
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            /*RemoveLoader();*/
            toastr.error("Server get error response.", "Error");
        }
    });
    return false;
});

function SetPasswordValidation() {
    $("#formSetPass").validate({
        rules: {
            NewPassword: { required: true },
            ConfirmPassword: { required: true }
        },
        highlight: function (element) {
            $(element).closest('.form-group').addClass('has-error');
        },
        unhighlight: function (element) {
            $(element).closest('.form-group').removeClass('has-error');
        },
        errorPlacement: function (error, element) {
            if (element.parent('.input-group').length) {
                error.insertAfter(element.parent());
            } else {
                error.insertAfter(element);
            }
        }
    });
}