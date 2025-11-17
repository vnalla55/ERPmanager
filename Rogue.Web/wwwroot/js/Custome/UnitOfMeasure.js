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

function SearchUnitOfMeasure() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#UnitOfMeasureGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchUnitOfMeasure();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("UnitOfMeasureGrid");
}

function deleteUnitOfMeasure(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/UnitOfMeasure/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#UnitOfMeasureGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function Edit(Id) {
    var _url = '/UnitOfMeasure/Edit';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { unitOfMeasureId: Id },
        success: function (result) {
            $("#addUnitOfMeasure").modal('show');
            $("#addUnitOfMeasure .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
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

$(document).ready(function () {
    $(document).on("submit", "#formUnitOfMeasure", function (e) {
        UnitOfMeasureValidation();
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
                    $("#addUnitOfMeasure").modal('hide');
                    $('#UnitOfMeasureGrid').data('kendoGrid').dataSource.read();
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

$(document).on("change", "#MeasureTypeId", function (e) {
    var _url = '/UnitOfMeasure/FillBaseUnitOfMeasureDdl?measureTypeId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#BaseUnitOfMeasureId").empty();
                $("#BaseUnitOfMeasureId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#BaseUnitOfMeasureId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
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

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

$(document).on("click", "#btnCancel", function (e) {
    $("#addUnitOfMeasure").modal('hide');
});

$(document).on("click", "#btnAddNewUnitOfMeasure", function (e) {
    var _url = '/UnitOfMeasure/AddUnitOfMeasure';
    $.ajax({
        url: _url,
        type: 'POST',
        success: function (result) {
            $("#addUnitOfMeasure").modal('show');
            $("#addUnitOfMeasure .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function UnitOfMeasureValidation() {
    $("#formUnitOfMeasure").validate({
        rules: {
            MeasureTypeId: { required: true },
            BaseUnitOfMeasureId: { required: true },
            UnitOfMeasureName: { required: true, maxlength: 300 }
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