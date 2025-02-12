$(document).ready(function () {
    if ($("#Id").val() == "00000000-0000-0000-0000-000000000000") {
        $("#Password").addClass("txtPassword");
    }

    $(document).on("submit", "#formUser", function (e) {
        VendorUserValidation();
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
                    window.location.href = "/Vendor/VendorUser/Index";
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

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function VendorUserValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formUser").validate({
        rules: {
            Status: { required: true },
            FirstName: { required: true },
            LastName: { required: true },
            Email: { required: true },
            //PhoneNumber: { required: true },
            PhoneNumber: { maxlength: 10, regex: "^[0-9]{10}$" },
            GLCode: { required: true },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },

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

    jQuery.validator.addClassRules('txtPassword', {
        required: true,
        minlength: 3,
        maxlength: 50
    });
}


$(document).on("change", "#StateId", function (e) {
    var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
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
                }
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", "#CountyId", function (e) {
    var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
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

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
});

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchUser() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#UserGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchUser();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("UserGrid");
}

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        //$("#" + gridName).data("kendoGrid").dataSource.read();
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}