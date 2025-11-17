$(document).ready(function () {
    $(document).on("submit", "#formCngPassword", function (e) {
        ChangePasswordValidation();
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
                    toastr.success(res.Message, "Success");
                    window.location.href = "MyAccount/Index";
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

    $(document).on("click", "#cndPassword", function () {
        $.ajax({
            url: 'MyAccount/PasswordChange',
            type: 'POST',
            success: function (result) {
                $("#modelCngpassword").modal('show');
                $('.modal-content').html(result)
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });

    });
});

function ChangePasswordValidation() {
    $("#formCngPassword").validate({
        rules: {
            OldPassword: {
                required: true 
            },
            NewPassword: {
                required: true
            },
            ConfirmPassword: {
                required: true,
                equalTo: "#NewPassword"
            }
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

$(document).ready(function () {

    $(".removelogo").click(function () {
        $(this).parent('div').parent('div').find('.logodelete').hide();
        $("#logofile").val('');
        $('#ProfilePhoto').val('');
    });


    $(document).on("change", "#StateId", function (e) {
        var _url = '/MyAccount/FillCountyDdl?stateId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#CountyId").empty();
                    $("#CountyId").append("<option value>-- Select --</option>");
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#CountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("change", "#CountyId", function (e) {
        var _url = '/MyAccount/FillCityDdl?countyId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#CityId").empty();
                    $("#CityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#CityId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("submit", "#formMyProfile", function (e) {
        MyProfileValidation();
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
                if (res.Code == 200) {
                    toastr.success(res.Message, "Success");
                    window.location.reload();
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.error("Server get error response.", "Error");
            }
        });
        return false;
    });

});

function MyProfileValidation() {

    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter Valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formMyProfile").validate({
        ignore: "",
        rules: {
            FirstName: { required: true, maxlength: 50 },
            LastName: { required: true, maxlength: 50 },
            PhoneNumber: { regex: "^[0-9]{10}$", maxlength: 10 },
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



var loadFile = function (event) {
    $('.logodelete').show();
    var output = document.getElementById('logooutput');
    output.src = URL.createObjectURL(event.target.files[0]);
    output.onload = function () {
        URL.revokeObjectURL(output.src) // free memory
    }
};