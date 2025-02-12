$(document).ready(function () {
    $(document).on("submit", "#formPerformanceReview", function (e) {
        PerformanceValidation();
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
                    $("#divLoading").show();
                    window.location.href = "Edit?Id=" + res.Data + "&IsViewOnly=" + false + "&IsShowPer=" + true;
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.error("Server get error response.", "Error");
            }
        });
        return false;
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

});


function PerformanceValidation() {
    $("#formPerformanceReview").validate({
        rules: {
            EmployeeName: { required: true },
            StartsFromDate: { required: true },
            EndToDate: { required: true }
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
function BackToEdit() {
    $("#divLoading").show();
    var UserId = $("#UserId").val();
    if (UserId == '00000000-0000-0000-0000-000000000000')
        window.location.href = "AddUser";
    else
        window.location.href = "Edit?Id=" + UserId + "&IsViewOnly=" + false + "&IsShowPer=" + true;
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
});
