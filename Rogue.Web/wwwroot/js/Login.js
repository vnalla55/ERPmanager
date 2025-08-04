$(document).on("submit", "#formLogin", function (e) {
    AddLoader();
    LoginValidation();
    e.preventDefault();
    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function () {
            if (!form.valid()) {
                RemoveLoader();
                return false;
            }
            else {
                return true;
            }
        },
        success: function (res) {
            debugger;
            if (res.Code == 200) {
                RemoveLoader();
                /*window.location.href = "/Dashboard/Index";*/
                window.location.href = res.RedirectUrl;
                /*toastr.success(res.Message, "Success");*/
            } else if (res.Code == 2000) {
                RemoveLoader();
                window.location.href = res.Data;
            } else {
                RemoveLoader();
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            RemoveLoader();
            toastr.error("Server get error response.", "Error");
        }
    });
    return false;
});

function LoginValidation() {
    $("#formLogin").validate({
        rules: {
            EmailId: { required: true },
            Password: { required: true }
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

$(document).on("submit", "#formFrgtPass", function (e) {
    AddLoader();
    ForgotPasswordValidation();
    e.preventDefault();
    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function () {
            if (!form.valid()) {
                RemoveLoader();
                return false;
            }
            else {
                return true;
            }
        },
        success: function (res) {
            if (res.Code == 200) {
                RemoveLoader();
                window.location.href = "/Home/Index";
            } else {
                RemoveLoader();
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            RemoveLoader();
            toastr.error("Server get error response.", "Error");
        }
    });
    return false;
});

$(document).on("click", "#btnForgotPassword", function () {
    window.location.href = "/Home/ForgotPassword";
});

function ForgotPasswordValidation() {
    $("#formFrgtPass").validate({
        rules: {
            ForgetEmail: { required: true }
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

function AddLoader() {
    $(".btnSignIn").html("<i class='fa fa-spinner fa-spin'></i> Loading");
    $(".btnSignIn").attr('disabled', 'disabled');
}

function RemoveLoader() {
    $(".btnSignIn").html("Login");
    $(".btnSignIn").removeAttr('disabled');
}
