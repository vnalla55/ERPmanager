function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {

    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formUOMforCustomerAndVendor'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $(".multireadonly").css({ "pointer-events": "none" });
        $('button').prop('disabled', false);
    }

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $('.noOfBaseUnitOfMeasure').on('input', function (event) {
        // Check UOM Type is count then ony INT Value type Otherwise Decimal is allowed.
        if ($('#MeasureTypeId option:selected').text().toLowerCase() == "count") {
            this.value = this.value.replace(/[^0-9]/g, '');
        }
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#UOMforCustomerAndVendorGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Unit of Measure (Name)", ColumnName)) {
            grid.showColumn("UnitOfMeasureName");
        }
        else {
            grid.hideColumn("UnitOfMeasureName");
        }
        if (findValueInArray("Main UOM Type", ColumnName)) {
            grid.showColumn("MeasureTypeName");
        }
        else {
            grid.hideColumn("MeasureTypeName");
        }
        if (findValueInArray("Base UOM Type", ColumnName)) {
            grid.showColumn("BaseUnitName");
        }
        else {
            grid.hideColumn("BaseUnitName");
        }
        if (findValueInArray("# of Base UOM", ColumnName)) {
            grid.showColumn("NoOfBaseUnitOfMeasure");
        }
        else {
            grid.hideColumn("NoOfBaseUnitOfMeasure");
        }
        if (findValueInArray("Pricelist Type", ColumnName)) {
            grid.showColumn("PriceListType");
        }
        else {
            grid.hideColumn("PriceListType");
        }
        if (findValueInArray("Company Name", ColumnName)) {
            grid.showColumn("CustomerOrVendorName");
        }
        else {
            grid.hideColumn("CustomerOrVendorName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });
    gridLoadHideColumn();

});


function gridLoadHideColumn() {
    var _url = '/UOMforCustomerAndVendor/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#UOMforCustomerAndVendorGrid").data("kendoGrid");
                    if (grid != undefined) {
                        var ColumnName = item.ColumnName;
                        if (item.IsVisible) {
                            grid.showColumn(ColumnName);
                        } else {
                            grid.hideColumn(ColumnName);
                        }
                    }
                });

                var newOrder = response.Data;
                var grid = $("#UOMforCustomerAndVendorGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                grid.reorderColumn(i, this);
                            }
                        });
                    }
                }

            }
        },
        error: function () {
        }
    });
}


function gridSaveColumn() {

    var grid = $("#UOMforCustomerAndVendorGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;

            arr.push(data);
        } else {
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/UOMforCustomerAndVendor/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () {
            }
        });
    } else {
        //toastr.info("Please select Setup Columns.", "Info");
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}
$("#columname").selectpicker({
    liveSearch: true
});

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}


function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/UOMforCustomerAndVendor/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchUOMforCustomerAndVendor() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#UOMforCustomerAndVendorGrid").data("kendoGrid").dataSource.page(1);
    }
}

function UOMforCustomerAndVendorApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#lblReason").text("Approve Reason ")
        $("#modal-common .modal-title").text("Approve Reason");
        return;
    }
    var _url = '/UOMforCustomerAndVendor/ApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#UOMforCustomerAndVendorGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function UOMforCustomerAndVendorReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#modal-common .modal-title").text("Reject Reason");
        return;
    }
    var _url = '/UOMforCustomerAndVendor/ApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#UOMforCustomerAndVendorGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var Id = $("#id").val();
    var statuscode = 3;
    if (txtReason.length > 300) {
        toastr.info("Maximum 300 characters are allowed!", "Validation");
        return false;
    }
    var _url = '/UOMforCustomerAndVendor/ApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                $('#UOMforCustomerAndVendorGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-common").modal('hide');
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-common").modal('hide');
});

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchUOMforCustomerAndVendor();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("UOMforCustomerAndVendorGrid");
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

$(document).on("submit", "#formUOMforCustomerAndVendor", function (e) {
    UOMforCustomerAndVendorValidation();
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
                /*window.location.href = "/UOMforCustomerAndVendor/Index";*/
                /*window.setTimeout(function () {*/
                    window.location.href = "/UOMforCustomerAndVendor/Index";
                /*}, 500);*/
                //if (res.Message.includes("Records")) {
                //    toastr.error(res.Message, "Error");
                //} else {
                //    toastr.success(res.Message, "Success");
                //}

            }
            else if (res.Code == 409) {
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

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    if ($('#PriceListTypeId option:selected').text().toLowerCase() == "asset") {
        $('.custvendorlist').hide();
    } else {
        $('.custvendorlist').show();
    }
});

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function UOMforCustomerAndVendorValidation() {
    $("#formUOMforCustomerAndVendor").validate({
        ignore: ".ignore",
        rules: {
            UnitOfMeasureName: { required: true },
            NoOfBaseUnitOfMeasure: { required: true, min: 1, step: false },
            MeasureTypeId: { required: true },
            BaseUnitOfMeasureId: { required: true },
            PriceListTypeId: { required: true },
            CustomerIdOrVendorIds: { required: true, ignore: true },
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

$(document).on("change", "#MeasureTypeId", function (e) {
    var _url = '/UOMforCustomerAndVendor/FillBaseUnitOfMeasureDdl?measureTypeId=' + $(this).val();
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

//$(document).on("change", "#UnitOfMeasureId", function (e) {
//    var _url = '/UOMforCustomerAndVendor/FillUnits?unitOfMeasureId=' + $(this).val();
//    $.ajax({
//        url: _url,
//        type: "Get",
//        dataType: "json",
//        traditional: true,
//        contentType: "application/json; charset=utf-8",
//        success: function (response, Status, xhr) {
//            if (response.Code == 200 && response.Data != undefined) {
//                $("#MeasureTypeName").val(response.Data.MeasureTypeName);
//                $("#BaseUnitOfMeasureName").val(response.Data.BaseUnitName);
//            }
//        },
//        error: function () {
//            //NotifyMsg("An error has occured!!!", "danger");
//        }
//    });
//});

$(document).on("change", "#PriceListTypeId", function (e) {
    if ($('#PriceListTypeId option:selected').text().toLowerCase() == "asset") {
        $('.custvendorlist').hide();
        return;
    } else {
        $('.custvendorlist').show();
    }
    var _url = '/UOMforCustomerAndVendor/FillCustomerIdOrVendorDdl?priceListTypeId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#CustomerIdOrVendorIds").empty();
                $("#CustomerIdOrVendorIds").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#CustomerIdOrVendorIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    $('.chosen-select-no-results').trigger('chosen:updated');
                }
            }
            //$CustomerIdOrVendorIds
            //$("#CustomerIdOrVendorIds").multiselect('refresh');
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

function deleteUOMforCustomerAndVendorRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/UOMforCustomerAndVendor/Delete?id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#UOMforCustomerAndVendorGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}


function UOMNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/UOMforCustomerAndVendor/UOMNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function UOMTypeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/UOMforCustomerAndVendor/UOMTypeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function BaseUOMTypeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/UOMforCustomerAndVendor/BaseUOMTypeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function UOMPriceListTypeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/UOMforCustomerAndVendor/UOMPriceListTypeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function UOMCompanyNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/UOMforCustomerAndVendor/UOMCompanyNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}