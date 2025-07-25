var index = 0;
var indexes = 0;
var PriceCost = [];
var CustomerPriceCost = [];
function showHideRow(row) {
    if ($("#" + row).is(':visible')) {
        $("#" + row).toggle();
    } else {
        var _url = '/ItemCodes/ViewHistoryDetail';
        $.ajax({
            url: _url,
            type: 'GET',
            data: { id: row },
            success: function (result) {
                $("#tbl-" + row + " tbody").html(result);
                $("#" + row).toggle();
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportChild() {
    var ItemCode = document.getElementById('ItemCodeId').value;
    return {
        itemCode: ItemCode,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportPriceCost() {
    var SearchText = document.getElementById('SearchPriceCostText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

$(document).on("click", "#btnAddPriceCost", function (e) {
    index = -1;
    var id = $("#ItemCodeId").val();
    var _url = '/ItemCodes/AddPriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel .modal-title").html("Add Price Cost");
            $("#StatusModel .modal-body").html(result);
            $("#StatusModel #GridDataUid").val('');
            var newId = $(result).find('.UniqueId').val();
            $("#StatusModel #UniqueId").val(newId);
            $("#GridDataUid").val('')
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});



$(document).on("change", "#IsAttachItemToEmployeeTitle", function (e) {
    if ($("#IsAttachItemToEmployeeTitle").prop("checked") == false) {
        $('#EmployeeTitleId').val('');
        $('.AttachItemToEmployeeTitle').hide();
    }
    else {
        $('.AttachItemToEmployeeTitle').show();
    }
});

$(document).on("click", "#btnAddVendorTaxRate", function (e) {
    indexes = -1;
    var id = $("#ItemCodeId").val();
    var _url = '/ItemCodes/AddVendorTaxRate';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel .modal-title").html("Add Vendor Tax");
            $("#StatusModel .modal-body").html(result);
            var newId = $(result).find('.UniqueId').val();
            $("#StatusModel #UniqueId").val(newId);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function deleteItemCodeRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ItemCodes/Delete";
        $.ajax({
            url: _url,
            data: { Id: id },
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    CommonGridRefresh();
                }
                else {
                    toastr.error(response.Message, "Error");
                }
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/ItemCodes/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function StatusFilterItem(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/ItemCodes/StatusFilterItem"
            }
        },
        optionLabel: "--Select--"
    });
}

function SearchItemCode() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ItemCodesGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchItemCode();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ItemCodesGrid");
}

function SearchPriceCost() {
    if (document.getElementById('SearchPriceCostText').value != null && document.getElementById('SearchPriceCostText').value.trim() != '') {
        $("#PriceCostGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchPriceCostText").keypress(function (event) {
    if (event.which == 13) {
        SearchPriceCost();
    }
});

function ClearPriceCostSearch() {
    $("#SearchPriceCostText").val('');
    ClearAllFilters("PriceCostGrid");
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

function ItemCodeApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }

    var statuscode = 2;
    var _url = '/ItemCodes/ItemCodeApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { icidS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                CommonGridRefresh();
                toastr.success(res.Message, "Success");
            } else if (res.Code == 300) {
                CommonGridRefresh();
                toastr.info(res.Message, "Info");

            } else if (res.Code == 424) {
                CommonGridRefresh();
                toastr.error(res.Message, "Error");
            } else {
                toastr.error(res.Message, "Error");
            }
            $('.checkAllJTList').prop('checked', false);

        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    if ($('#ItemCodesGrid').length > 0)
        $('#ItemCodesGrid').data('kendoGrid').dataSource.read();
    if ($('#ItemCodesGridChild').length > 0)
        $('#ItemCodesGridChild').data('kendoGrid').dataSource.read();
}

function ItemCodeReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#modal-common #id").val(Id);
        $("#modal-common #statusCode").val(3)
        $("#modal-common #lblReason").text("Reject Reason ")
        $("#modal-common .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/ItemCodes/ItemCodeApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#ItemCodesGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

$(document).on("submit", "#formPriceCost", async function (e) {
    PriceCostValidation();
    e.preventDefault();
    var form = $(this);

    if (!form.valid()) {
        return false;
    }

    var obj = {
        VendorId: $("#VendorId").val(),
        UOMforCustomerAndVendorId: $("#UOMforCustomerAndVendorId").val(),
        PriceCostInfoId: $("#PriceCostInfoId").val(),
        ItemCodeId: $("#ItemCodeId").val(),
        UniqueId: $("#UniqueId").val(),
        Price: $("#Price").val(),
        DataUId: $("#GridDataUid").val(),
        VendorName: $("#VendorId option:selected").text(),
        UnitOfMeasureName: $("#UOMforCustomerAndVendorId option:selected").text(),
        ApprovedStatus: $("#ApprovedStatus").val(),
        ApprovedStatusText: $("#ApprovedStatusText").val(),
        Status: "AddOrUpdate"
    };

    // Local duplicate check
    if (checkDuplicate(obj)) {
        return false;
    }
    var isDuplicate = await checkDuplicateAndProcess(obj);
    if (isDuplicate) {
        toastr.info('This Vendor and UOM record already exists!', 'Validation');
        return false;
    }
    var uId = $("#GridDataUid").val();
    var grid = $("#ItemPriceCostGrid").data("kendoGrid");
    var row = grid.tbody.find("tr[data-uid='" + uId + "']");

    if (row.length > 0) {
        var dataItem = grid.dataItem(row);
        dataItem.VendorName = obj.VendorName;
        dataItem.UnitOfMeasureName = obj.UnitOfMeasureName;
        dataItem.Price = obj.Price;
        dataItem.ApprovedStatus = obj.ApprovedStatus;
        dataItem.UOMforCustomerAndVendorId = obj.UOMforCustomerAndVendorId;
        dataItem.VendorId = obj.VendorId;
        dataItem.ApprovedStatusText = obj.ApprovedStatusText;
        dataItem.DataUId = obj.DataUId;
        grid.dataSource.sync();

        var existingIndex = PriceCost.findIndex(item => item.UniqueId === obj.UniqueId);
        if (existingIndex !== -1) {
            PriceCost.splice(existingIndex, 1);
        }
        PriceCost.push(obj);
    } else {
        var addedRow = grid.dataSource.add(obj);
        obj.DataUId = addedRow.uid;
        PriceCost.push(obj);
    }

    SaveOrUpdatePriceCost(obj);
    $("#dataUid").val('');
    $("#StatusModel").modal('hide');
    return false;
});

function checkDuplicate(obj) {
    var isDuplicate = false;
    PriceCost.forEach(function (existingObj) {
        if (existingObj.VendorId === obj.VendorId &&
            existingObj.UOMforCustomerAndVendorId === obj.UOMforCustomerAndVendorId &&
            existingObj.DataUId !== obj.DataUId) {
            toastr.info('This Vendor and UOM record already exists!', 'Validation');
            isDuplicate = true;
            return false;
        }
    });
    return isDuplicate;
}

async function checkDuplicateAndProcess(obj) {
    var isDuplicate = false;
    var _url = '/ItemCodes/ItemPriceConstDuplicateCheck?ItemCodeId=' + obj.ItemCodeId +
        "&VendorId=" + obj.VendorId +
        "&UOMforCustomerAndVendorId=" + obj.UOMforCustomerAndVendorId +
        "&PriceCostInfoId=" + obj.PriceCostInfoId;

    await $.ajax({
        url: _url,
        type: 'POST',
        async: true,
        success: function (result) {
            isDuplicate = result.Data;
        },
        error: function (jqXHR) {
            console.error("Server error during duplicate check.", jqXHR);
        }
    });
    return isDuplicate;
}
function updateTempValue(grid, row, columnName, newValue, isHtml) {
    var columnIndex = grid.columns.findIndex(function (col) {
        return col.field === columnName;
    });
    if (isHtml == undefined) {
        grid.tbody.find("tr[data-uid='" + $("#dataUid").val() + "']").find("td").eq(columnIndex).text(newValue);
    } else {
        grid.tbody.find("tr[data-uid='" + $("#dataUid").val() + "']").find("td").eq(columnIndex).append(newValue);
    }
}
function checkDuplicate(obj) {
    var isDuplicate = false;

    // Iterate over existing PriceCost array
    PriceCost.forEach(function (existingObj) {
        if (existingObj.VendorId == obj.VendorId &&
            existingObj.UOMforCustomerAndVendorId == obj.UOMforCustomerAndVendorId &&
            existingObj.DataUId != obj.DataUId) {
            toastr.info('This Vendor and UOM record already exists!', 'Validation');
            isDuplicate = true;
            return false; // Break out of the loop
        }
    });

    return isDuplicate;
}
$(document).on("submit", "#formVendorTaxRate", function (e) {
    VendorTaxRateValidation();
    e.preventDefault();

    var taxSelect = document.getElementById("TaxId");
    var taxSelectedText = taxSelect.options[taxSelect.selectedIndex].text;
    var vendorSelect = document.getElementById("VendorId");
    var VenorText = vendorSelect.options[vendorSelect.selectedIndex].text;
    var uniqueId = $("#UniqueId").val();

    var IsDupRec = false;
    $('#tblVendorTaxRate > tbody > tr.data-item').each(function () {
        var compare_row_vendor = $(this).find(".vendor").text();
        var compare_row_tax = $(this).find(".taxName").text();
        var uniqueId1 = $(this).find(".UniqueId").val();
        if (VenorText == compare_row_vendor && taxSelectedText == compare_row_tax && uniqueId1 != uniqueId) {
            toastr.info('This Vendor and Tax record already exists!', 'Validation');
            IsDupRec = true;
        }
    });
    if (IsDupRec)
        return false;

    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function (arr, $form, options) {
            if (!form.valid()) {
                return false;
            }
            else {
                var skillsSelect = document.getElementById("TaxId");
                var selectedText = skillsSelect.options[skillsSelect.selectedIndex].text;
                arr.push({ name: "TaxName", value: selectedText, type: "string" });
                var VendorSelect = document.getElementById("VendorId");
                var VenorText = VendorSelect.options[VendorSelect.selectedIndex].text;
                arr.push({ name: "VendorName", value: VenorText, type: "string" });
                return true;
            }
        },
        success: function (res) {
            if (indexes != -1) {
                if (indexes == 0) {
                    $("#tblVendorTaxRate > tbody > tr").eq(0).remove();
                    $("#tblVendorTaxRate > tbody").prepend(res);
                    indexes = 0;
                }
                else {
                    $("#tblVendorTaxRate tr").eq(indexes + 1).remove();
                    $('#tblVendorTaxRate > tbody > tr').eq(indexes - 1).after(res);
                }
            }
            else {
                $('#tblVendorTaxRate > tbody').append(res);
            }
            $("#StatusModel #UniqueId").val('');
            $("#StatusModel").modal('hide');
            $("#divLoading").hide();
        },
        Errors: function () {
            toastr.success("Server get error response.", "Success");
            $("#divLoading").hide();
        }
    });
    return false;
});

function PriceCostValidation() {
    $("#formPriceCost").validate({
        rules: {
            VendorId: { required: true },
            UnitOfMeasureId: { required: true },
            Price: { required: true, min: 1 }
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

function VendorTaxRateValidation() {
    $("#formVendorTaxRate").validate({
        rules: {
            VendorId: { required: true },
            TaxId: { required: true },
            TaxRatePercentage: { required: true, min: 1, max: 100 }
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

// SuperAdmin Reason In Reject
$(document).on("click", "#btnOk", function (e) {
    var txtReason = $("#modal-common #txtReason").val();
    var status = parseInt($("#modal-common #statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }

    var icIdS = [];

    if ($("#modal-common #id").val() != "" && $("#modal-common #id").val() != null) {
        icIdS.push($("#modal-common #id").val());
    } else if ($("#modal-common #idsList").val() != "" && $("#modal-common #idsList").val() != null) {
        icIdS = $("#modal-common #idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }

    var _url = '/ItemCodes/ItemCodeApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { icidS: icIdS, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                CommonGridRefresh();
                toastr.success(res.Message, "Success");
                ClearCommonModal();
            } else if (res.Code == 300) {
                CommonGridRefresh();
                toastr.info(res.Message, "Info");
                ClearCommonModal();
            } else if (res.Code == 424) {
                CommonGridRefresh();
                toastr.error(res.Message, "Error");
                ClearCommonModal();
            }
            else {
                toastr.error(res.Message, "Error");
            }
            $('.checkAllJTList').prop('checked', false);
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-common").modal('hide');
});


//now not itemclass based on itemcategory
$(document).on("change", "#ItemCategoryId", function (e) {
    //    var _url = '/ItemCodes/FillItemClassDdl?categoryId=' + $(this).val();
    //    $.ajax({
    //        url: _url,
    //        type: "Get",
    //        dataType: "json",
    //        traditional: true,
    //        contentType: "application/json; charset=utf-8",
    //        success: function (response, Status, xhr) {
    //            if (response.Code == 200 && response.Data != undefined) {
    //                $("#ItemClassId").empty();
    //                $("#ItemClassId").append("<option value>-- Select --</option>");
    //                if (response.Data.length > 0) {
    //                    for (var i = 0; i < response.Data.length; i++) {
    //                        $("#ItemClassId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
    //                    }
    //                }
    //            }
    //        },
    //        error: function () {
    //            //NotifyMsg("An error has occured!!!", "danger");
    //        }
    //    });

    var itemCategory = $("#ItemCategoryId option:selected").text() != '' ? $("#ItemCategoryId option:selected").text().trim() : '';
    if (itemCategory == 'Employee') {
        //var hiddenvalue = $('#hdnItemDescription').val();
        $('#formItemCodes .ItemDescriptionTitle').val('');
        $('#formItemCodes .ItemDescription').val('');
        $('#formItemCodes .ItemDescriptionTitle').css('display', 'inline-block');
        $('#formItemCodes .ItemDescription').css('display', 'none');

    }
    else {
        $('#formItemCodes .ItemDescriptionTitle').val('');
        $('#formItemCodes .ItemDescription').val('');
        $('#formItemCodes .ItemDescriptionTitle').css('display', 'none');
        $('#formItemCodes .ItemDescription').css('display', 'inline-block');
    }

});


//Now not bind glcode & catgory mapping remove so
//$(document).on("change", "#GLCodeIdIncome", function (e) {
//    var _url = '/ItemCodes/FillItemCategoryDdl?glCodeId=' + $(this).val();
//    $.ajax({
//        url: _url,
//        type: "Get",
//        dataType: "json",
//        traditional: true,
//        contentType: "application/json; charset=utf-8",
//        success: function (response, Status, xhr) {
//            if (response.Code == 200 && response.Data != undefined) {
//                $("#ItemCategoryId").empty();
//                $("#ItemCategoryId").append("<option value>-- Select --</option>");
//                if (response.Data.length > 0) {
//                    for (var i = 0; i < response.Data.length; i++) {
//                        $("#ItemCategoryId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
//                    }
//                    /*$("#ItemClassId").val(response.Data[0].Value);*/
//                }
//            }
//        },
//        error: function () {
//            //NotifyMsg("An error has occured!!!", "danger");
//        }
//    });
//});

var itemCategory = $("#ItemCategoryId option:selected").text() != '' ? $("#ItemCategoryId option:selected").text().trim() : '';
if (itemCategory == 'Employee') {
    var hiddenvalue = $('#hdnItemDescription').val();
    $('.ItemDescriptionTitle').val(hiddenvalue);
    $('.ItemDescription').val(hiddenvalue);
    $('.ItemDescriptionTitle').css('display', 'inline-block');
    $('.ItemDescription').css('display', 'none');
}
else {
    var hiddenvalue = $('#hdnItemDescription').val();
    $('.ItemDescriptionTitle').val(hiddenvalue);
    $('.ItemDescription').val(hiddenvalue);
    $('.ItemDescriptionTitle').css('display', 'none');
    $('.ItemDescription').css('display', 'inline-block');
}

$('#parentHorizontalTab').easyResponsiveTabs({
    type: 'default', //Types: default, vertical, accordion
    width: 'auto', //auto or any width like 600px
    fit: true, // 100% fit in a container
    tabidentify: 'hor_1', // The tab groups identifier
    activate: function (event) { // Callback function if tab is switched
        var $tab = $(this);
        var $info = $('#nested-tabInfo');
        var $name = $('span', $info);
        $name.text($tab.text());
        $info.show();
    }
});
$(window).on('beforeunload', function () {
    var ItemCodeGrid = $("#ItemCodesGrid").data("kendoGrid");
    if (ItemCodeGrid) {
        try {
            var ItemCodeGridState = ItemCodeGrid.getOptions();
            localStorage.setItem("ItemCodesList", kendo.stringify(ItemCodeGridState));
        } catch (e) {
            console.warn("Error saving grid state:", e);
        }
    }
});
$(document).ready(function () {
    $(document).off("submit", "#formItemCodes").on("submit", "#formItemCodes", function (e) {
        e.preventDefault();
        if ($("#ListOfGLCodeBillable").val() != undefined && $("#ListOfGLCodeNonBillable").val() != undefined) {
            toastr.error("Please select any one GL Code!", "Error");
            return false;
        }

        var itemCategory = $("#ItemCategoryId option:selected").text() != '' ? $("#ItemCategoryId option:selected").text().trim() : ''
        if (itemCategory == 'Employee') {
            $('.ItemDescription').val($('.ItemDescriptionTitle').val());
        }
        else {
            $('.ItemDescription').val($('.ItemDescription').val());
        }
        ItemCodesalidation();


        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    return false;
                }
                else {
                }
            },
            success: function (res) {

                if (res.Code == 200) {
                    localStorage.setItem("CurrentTab", "");
                    if (window.location.pathname.toLowerCase().startsWith("/manageemployees")) {
                        $("#itemCodePartialWrapper").slideUp("fast", function () {
                            $(this).remove();
                        });
                    } else {
                        window.location.href = "Index";
                    }
                    toastr.success(res.Message, "Success");
                    $("#divLoading").hide();
                } else {
                    toastr.error(res.Message, "Error");
                    $("#divLoading").hide();
                }
                $("#divLoading").hide();
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
                $("#divLoading").hide();
            }
        });
        return false;
    });

    $(document).off("submit", "#formItemCodesChild").on("submit", "#formItemCodesChild", function (e) {
        e.preventDefault();

        var form = $(this);

        if ($("#AddMoreItem #ListOfGLCodeBillable").val() !== undefined &&
            $("#AddMoreItem #ListOfGLCodeNonBillable").val() !== undefined) {
            toastr.error("Please select any one GL Code!", "Error");
            return false;
        }

        var itemCategory = $("#AddMoreItem #ItemCategoryId option:selected").text()?.trim() || '';
        if (itemCategory === 'Employee') {
            $('#AddMoreItem .ItemDescription').val($('#AddMoreItem .ItemDescriptionTitle').val());
        } else {
            $('#AddMoreItem .ItemDescription').val($('#AddMoreItem .ItemDescription').val());
        }

        //ItemCodesalidationChild();

        form.ajaxSubmit({
            beforeSubmit: function () {
                return form.valid();
            },
            success: function (res) {
                $("#divLoading").hide();

                if (res.Code === 200) {
                    toastr.success(res.Message, "Success");

                    // Close and clean modal
                    $('#AddMoreItem').modal('hide');
                    $('body').removeClass('modal-open'); // Important for edit
                    $('.modal-backdrop').remove();       // Clean up black overlay
                    $('#AddMoreItem .modal-body').html(""); // Reset modal content

                    setTimeout(function () {
                        var grid = $("#ItemCodesGridChild").data("kendoGrid");
                        if (grid && grid.dataSource) {
                            grid.dataSource.read();
                        } else {
                            console.warn("ItemCode List not found or not initialized.");
                        }
                    }, 500);
                } else {
                    toastr.error(res.Message || "Something went wrong", "Error");
                }
            },
            error: function () {
                $("#divLoading").hide();
                toastr.error("Server error occurred.", "Error");
            }
        });
        return false;
    });

    try {
        var ItemCodeGridState = localStorage.getItem("ItemCodesList");
        if (ItemCodeGridState) {
            var grid = $("#ItemCodesGrid").data("kendoGrid");
            grid.setOptions(JSON.parse(ItemCodeGridState));
        }
    } catch (e) {
        localStorage.removeItem("ItemCodesList");
        if ($('#ItemCodesGrid').length) {
            $("#ItemCodesGrid").data("kendoGrid").dataSource.read();
        toastr.warning("Grid layout reset due to outdated configuration.");
        }
    }
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $("#GLCodeIdIncome").select2({
        templateResult: function (option) {
            if (!option.id) {
                return option.text;
            }
            // Get the parent label from the data attribute
            var parentLabel = $(option.element).data('parent-label');
            var $option = $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
            return $option;
        },
        templateSelection: function (option) {
            return option.text;
        }
    });

    $("#GLCodeIdExpense").select2({
        templateResult: function (option) {
            if (!option.id) {
                return option.text;
            }
            // Get the parent label from the data attribute
            var parentLabel = $(option.element).data('parent-label');
            var $option = $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
            return $option;
        },
        templateSelection: function (option) {
            return option.text;
        }
    });

    $("#GLCodeIdExpenseNonBillable").select2({
        templateResult: function (option) {
            if (!option.id) {
                return option.text;
            }
            // Get the parent label from the data attribute
            var parentLabel = $(option.element).data('parent-label');
            var $option = $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
            return $option;
        },
        templateSelection: function (option) {
            return option.text;
        }
    });


    $("#ItemCategoryId").select2({
        templateResult: function (option) {
            if (!option.id) {
                return option.text;
            }
            // Get the parent label from the data attribute
            var parentLabel = $(option.element).data('parent-label');
            var $option = $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
            return $option;
        },
        templateSelection: function (option) {
            return option.text;
        }
    });

    if ($("#IsAttachItemToEmployeeTitle").prop("checked") == false) {
        $('#EmployeeTitleId').val('');
        $('.AttachItemToEmployeeTitle').hide();
    }
    else {
        $('.AttachItemToEmployeeTitle').show();
    }

    // Fix for modal dropdowns inside #AddMoreItem
    $('#AddMoreItem #ItemCategoryId, #AddMoreItem #GLCodeIdIncome, #AddMoreItem #GLCodeIdExpense, #AddMoreItem #GLCodeIdExpenseNonBillable').select2({
        dropdownParent: $('#AddMoreItem .modal-content'),
        templateResult: function (option) {
            if (!option.id) return option.text;
            var parentLabel = $(option.element).data('parent-label');
            return $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
        },
        templateSelection: function (option) {
            return option.text;
        }
    });

    var CurrentTab = localStorage.getItem("CurrentTab");
    if (CurrentTab != undefined && CurrentTab != "" && CurrentTab != null) {
        $(CurrentTab).trigger('click');
    }

    $('input[type=radio][name=IsCustomerRate]').change(function () {
        if ($('input[name=IsCustomerRate]:checked').val() == "True") {
            $("#PriceSheetClassCategoryId").addClass("priceSheetCatRequired");
        }
        else {
            $("#PriceSheetClassCategoryId").removeClass("priceSheetCatRequired");
        }
    });

    $("#btnDelete").click(function () {
        var idArr = [];

        var grid = $("#ItemCodesGrid").data("kendoGrid");

        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            idArr.push(dataItem.id);
        });
        var _url = '/ItemCodes/Deletes';
        if (idArr.length > 0) {
            if (confirm("Are you sure you want to delete selected Item?")) {
                $.ajax({
                    url: _url,
                    type: 'POST',
                    dataType: 'json',
                    data: { IdList: idArr },
                    success: function (res) {
                        if (res.Code == 200) {
                            $('#ItemCodesGrid').data('kendoGrid').dataSource.read();
                            toastr.success(res.Message, "Success");
                        }
                        else {
                            toastr.success(res.Message, "Error");
                        }
                    },
                    error: function (err) {
                        toastr.error(err, "Error");
                    }
                });
            }
        }
        else {
            toastr.info('Please select at least one Item.', "Validation");
        }
    });

    $("#unitOfMeasure").select2();

    $("#ItemUnitOfMeasures").change(function () {
        $(".rentalUnit").hide();
        $(".purchaseUnit").hide();
        $(".leaseUnit").hide();
        $(".salesUnit").hide();
        var ColumnName = $("#ItemUnitOfMeasures").val();
        if (ColumnName != null && ColumnName != undefined) {
            if (findValueInArray("1", ColumnName)) {
                $('#maintable td:nth-child(3),th:nth-child(2)').show();
            }
            else {
                $('#maintable td:nth-child(3),th:nth-child(2)').hide();
            }
            if (findValueInArray("2", ColumnName)) {
                $('#maintable td:nth-child(4),th:nth-child(3)').show();
            }
            else {
                $('#maintable td:nth-child(4),th:nth-child(3)').hide();
            }
            if (findValueInArray("3", ColumnName)) {
                $(".salesUnit").show();
            }
            else {
                $(".salesUnit").hide();
                $("#SalesUnitId").val("");
                $("#SalesHourlyStart").val("");
                $("#SalesHourlyEnd").val("");
                $("#SalesDailyStart").val("");
                $("#SalesDailyEnd").val("");
                $("#SalesDailyUnit").val("");
                $("#SalesWeeklyStart").val("");
                $("#SalesWeeklyEnd").val("");
                $("#SalesWeeklyUnit").val("");
                $("#SalesMonthlyStart").val("");
                $("#SalesMonthlyEnd").val("");
                $("#SalesMonthlyUnit").val("");
            }

            if (findValueInArray("4", ColumnName)) {
                $('#maintable td:nth-child(5),th:nth-child(4)').show();
            }
            else {
                $('#maintable td:nth-child(5),th:nth-child(4)').hide();
            }

            if (findValueInArray("1", ColumnName)) {
                $(".rentalUnit").show();
            }
            else {
                $(".rentalUnit").hide();
                $("#RentalUnitId").val("");
                $("#RentalHourlyStart").val("");
                $("#RentalHourlyEnd").val("");
                $("#RentalDailyStart").val("");
                $("#RentalDailyEnd").val("");
                $("#RentalDailyUnit").val("");
                $("#RentalWeeklyStart").val("");
                $("#RentalWeeklyEnd").val("");
                $("#RentalWeeklyUnit").val("");
                $("#RentalMonthlyStart").val("");
                $("#RentalMonthlyEnd").val("");
                $("#RentalMonthlyUnit").val("");
            }
            if (findValueInArray("3", ColumnName)) {
                $(".salesUnit").show();
            }
            else {
                $(".salesUnit").hide();
                $("#SalesUnitGLCodeId").val("")
                $("#SalesUnitId").val("");
                $("#SalesHourlyStart").val("");
                $("#SalesHourlyEnd").val("");
                $("#SalesDailyStart").val("");
                $("#SalesDailyEnd").val("");
                $("#SalesDailyUnit").val("");
                $("#SalesWeeklyStart").val("");
                $("#SalesWeeklyEnd").val("");
                $("#SalesWeeklyUnit").val("");
                $("#SalesMonthlyStart").val("");
                $("#SalesMonthlyEnd").val("");
                $("#SalesMonthlyUnit").val("");
            }
            if (findValueInArray("2", ColumnName)) {
                $(".purchaseUnit").show();
            }
            else {
                $(".purchaseUnit").hide();
                $("#PurchaseUnitGLCodeId").val("")
                $("#PurchaseUnitId").val("");
            }
            if (findValueInArray("4", ColumnName)) {
                $(".leaseUnit").show();
            }
            else {
                $(".leaseUnit").hide();
                $("#LeaseUnitId").val();
                $("#LeaseUnitGLCodeId").val("")
                $("#LeaseUnitMonthlyDays").val(0);
            }
        }

    });

    $("#ItemUnitOfMeasures").trigger("change");
    $(document).on("click", "#btnAddVendor", function () {
        var ddlVendor = document.getElementById('ListOfVendor');
        var vendorid = $("#ListOfVendor").val();
        var itemcodeid = $("#ItemCodeId").val();
        if (vendorid != "" && vendorid != undefined) {
            var skillsSelect = document.getElementById("ListOfVendor");
            var selectedText = skillsSelect.options[skillsSelect.selectedIndex].text;
            ddlVendor.remove(ddlVendor.selectedIndex);
            var _url = '/ItemCodes/AddVendor';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { vendorId: vendorid, vendorName: selectedText, itemCodeId: itemcodeid },
                success: function (result) {
                    $('#maintable').append(result);
                    $("#ItemUnitOfMeasures").trigger("change");
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
            //var rowCount = $('.data-vendor').length;
            //var contactdiv = '<tr class="data-vendor">' +
            //    '<td name="ItemPriceCostInfos[' + rowCount + '].VendorId" id="ItemPriceCostInfos_' + rowCount + '__VendorId" class="id" style="visibility:hidden"><input type="text" name="ItemPriceCostInfos[' + rowCount + '].VendorId" id="ItemPriceCostInfos_' + rowCount + '__VendorId" class="form-control form-control-sm grid-input-max-w-sm d-inline-block VendorId" value="' + vendorid + '" type="text" placeholder="Id" /></td>' +
            //    '<td class="VendorName"><a name="ItemPriceCostInfos[' + rowCount + '].VendorName" id="ItemPriceCostInfos_' + rowCount + '__VendorName" onclick="ViewVendor(' + vendorid + ',' + itemCodeId+')" href="#">' + selectedText + '</a></td>' +
            //    '<td><input type="text" name="ItemPriceCostInfos[' + rowCount + '].RentalHourlyRate" id="ItemPriceCostInfos_' + rowCount + '__RentalHourlyRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Hourly Rate" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].RentalDailyRate" id="ItemPriceCostInfos_' + rowCount + '__RentalDailyRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Dailly Rate" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].RentalWeeklyRate" id="ItemPriceCostInfos_' + rowCount + '__RentalWeeklyRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Weekly Rate" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].RentalMonthlyRate" id="ItemPriceCostInfos_' + rowCount + '__RentalMonthlyRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Monthly Rate" /></td>' +
            //    '<td><input type="text" name="ItemPriceCostInfos[' + rowCount + '].PurchaseRate" id="ItemPriceCostInfos_' + rowCount + '__PurchaseRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="EA" /></td>' +
            //    '<td><input type="text" name="ItemPriceCostInfos[' + rowCount + '].SalesHourlyRate" id="ItemPriceCostInfos_' + rowCount + '__SalesHourlyRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Hourly Rate" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].SalesDailyRate" id="ItemPriceCostInfos_' + rowCount + '__SalesDailyRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Dailly Rate" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].SalesWeeklyRate" id="ItemPriceCostInfos_' + rowCount + '__SalesWeeklyRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Weekly Rate" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].SalesMonthlyRate" id="ItemPriceCostInfos_' + rowCount + '__SalesMonthlyRate" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Monthly Rate" /></td>' +
            //    '<td><input type="text" name="ItemPriceCostInfos[' + rowCount + '].SalesTax" id="ItemPriceCostInfos_' + rowCount + '__SalesTax" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Sales Tax" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].StateTax"  id="ItemPriceCostInfos_' + rowCount + '__StateTax" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="State Tax" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].CitySalesTax" id="ItemPriceCostInfos_' + rowCount + '__CitySalesTax" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="City Sales Tax" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].AdditionalFees" id="ItemPriceCostInfos_' + rowCount + '__AdditionalFees" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Additional Fees" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].TerpTax" id="ItemPriceCostInfos_' + rowCount + '__TerpTax" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Terp Tax" /><input type="text" name="ItemPriceCostInfos[' + rowCount + '].EnvironmentalFees" id="ItemPriceCostInfos_' + rowCount + '__EnvironmentalFees" class="form-control form-control-sm grid-input-max-w-sm d-inline-block" type="text" placeholder="Enver Fees" /></td>' +
            ///*'<td class="text-center"> <a href="#" class="grid-icon"><i class="far fa-edit"></i></a> <a href="#" class="grid-icon text-success" title="Approve"><i class="fas fa-check"></i></a> <a href="#" class="grid-icon" title="Reject"><i class="far fa-times-circle"></i></a> </td>' +*/
            //    '<td class="text-center"></a> <a href="#" class="grid-icon text-success" title="Approve"><i class="fas fa-check"></i></a> <a href="#" class="grid-icon" onclick="ViewVendor(' + vendorid + ',' + itemCodeId +')" title="View Vendor"><i class="far fa-eye"></i></a>  <a href="#" class="grid-icon" onclick="PriceCostAppreje(0, 3, this)" title="Reject"><i class="far fa-times-circle"></i></a> </td>' +
            //    '</tr>';
            //$('#maintable').append(contactdiv);// Adding these controls to Main table class
        }
        else {
            toastr.error("Please Select Vendor.", "Error");
        }
    });

    $(document).on("change", "#IsSerialNumber", function (e) {
        if ($(this).val() == 'Yes') {
            $("#SerialNumber").addClass("srlRequired");
        }
        else {
            $("#SerialNumber").removeClass("srlRequired");
        }
    });
    $(document).on("change", ".ItemDescriptionTitle", function (e) {
        var itemCategory = $("#ItemCategoryId option:selected").text();
        if (itemCategory == 'Employee') {
            $('.ItemDescription').val($('.ItemDescriptionTitle').val());
        }
        else {
            $('.ItemDescription').val($('.ItemDescription').val());
        }
    });
    //ItemDescriptionTitle

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });


    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
        //var grid = $("#ItemCodesGrid").data("kendoGrid");
        //$(".inner").sortable({
        //    update: function (event, ui) {
        //        var newOrder = new Array();
        //        $("#columname option").each(function () {
        //            newOrder.push($(this).val());
        //        });

        //        var columns = grid.columns;
        //        for (var i = 0; i < columns.length; i++) {
        //            var field = newOrder[i];
        //            $(grid.columns).each(function () {
        //                var c = FindColumnUsingName(field);
        //                if (columns[i].title != field) {
        //                    grid.reorderColumn(i, c);
        //                }
        //            });
        //        }
        //    }
        //});
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#ItemCodesGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Item Code", ColumnName)) {
            grid.showColumn("ItemCodeName");
        }
        else {
            grid.hideColumn("ItemCodeName");
        }
        if (findValueInArray("Item Description", ColumnName)) {
            grid.showColumn("ItemDescription");
        }
        else {
            grid.hideColumn("ItemDescription");
        }
        if (findValueInArray("Item Category", ColumnName)) {
            grid.showColumn("ItemCategoryName");
        }
        else {
            grid.hideColumn("ItemCategoryName");
        }
        if (findValueInArray("Item Class", ColumnName)) {
            grid.showColumn("ItemClassName");
        }
        else {
            grid.hideColumn("ItemClassName");
        }
        if (findValueInArray("GL Code-Income", ColumnName)) {
            grid.showColumn("GLCodeIncome");
        }
        else {
            grid.hideColumn("GLCodeIncome");
        }
        if (findValueInArray("GL Code-Expense", ColumnName)) {
            grid.showColumn("GLCodeExpense");
        }
        else {
            grid.hideColumn("GLCodeExpense");
        }
        if (findValueInArray("Item Status", ColumnName)) {
            grid.showColumn("StatusText");
        }
        else {
            grid.hideColumn("StatusText");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });
    gridLoadHideColumn();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#ItemCodesGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

});

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#ItemCodesGrid").data("kendoGrid");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var approvedStatus = $(this).attr("data-approvedstatus");
        if (approvedStatus == "1") {
            var dataItem = grid.dataItem(row);
            idSArr.push(dataItem.id);
        }
    });

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/ItemCodes/ItemCodeApproveReject',
                    data: { icidS: idSArr, status: status },
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            CommonGridRefresh();
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            CommonGridRefresh();
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            CommonGridRefresh();
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            toastr.error(res.Msg, "Error");
                        }
                        $('.checkAllJTList').prop('checked', false);

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
        }
        else {
            if (!confirm('Are you sure, you want to Reject ?')) {
                return;
            }
            else {
                $("#modal-common").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(3)
                $("#lblReason").text("Reject Reason ")
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one ItemCode  when the status is pending.", "Validation");
    }
}

//function FindColumnUsingName(columnname) {
//    var grid = $("#ItemCodesGrid").data("kendoGrid");
//    var columns = grid.columns;
//    for (var i = 0; i < columns.length; i++) {
//        if (grid.columns[i].title == columnname) {
//            return grid.columns[i];
//        }
//    }
//}

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function gridLoadHideColumn() {
    var _url = '/ItemCodes/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ItemCodesGrid").data("kendoGrid");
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
                newOrder.unshift({ ColumnName: 'Select' });

                var grid = $("#ItemCodesGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === "Select" || this.title === "Select") {
                                grid.reorderColumn(0, this); // Move "select" to index 0
                            } else {
                                if (this.field === field.ColumnName) {
                                    grid.reorderColumn(i, this);
                                }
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

function ModalHide() {
    $('#AddMoreItem').modal('hide');
}
function gridSaveColumn() {
    var grid = $("#ItemCodesGrid").data("kendoGrid");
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

    ////for (var i = 0; i < columns.length; ++i) {
    ////    var data = {};
    ////    if (columns[i].hidden) {
    ////        data.ColumnName = columns[i].field;
    ////        data.DisplayName = columns[i].title;
    ////        data.IsVisible = false;
    ////        if (data.ColumnName != 'ItemCodeId') {
    ////            arr.push(data);
    ////        }
    ////    } else {
    ////        data.ColumnName = columns[i].field;
    ////        data.DisplayName = columns[i].title;
    ////        data.IsVisible = true;
    ////        if (data.ColumnName != 'ItemCodeId') {
    ////            arr.push(data);
    ////        }
    ////        //arr.push(data);
    ////    }
    ////}

    ////var columnList = JSON.stringify(columnsLists);
    if (arr.length > 0) {
        var _url = '/ItemCodes/SaveGridColumnDynamic';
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

function ViewVendor(id, ItemCodeId) {
    window.location.href = "ViewVendor?vendorId=" + id + "&itemCodeId=" + ItemCodeId;
}


function ItemCodesalidation() {
    jQuery.validator.addClassRules('MItemCodeName', {
        required: true
    });
    jQuery.validator.addClassRules('mitemcatid', {
        required: true
    });
    jQuery.validator.addClassRules('MItemClassId', {
        required: true
    });
    jQuery.validator.addClassRules('mglincome', {
        required: true
    });
    jQuery.validator.addClassRules('mglexpense', {
        required: true
    });
    jQuery.validator.addClassRules('mstatus', {
        required: true
    });
    $("#formItemCodes").validate({
        ignore: "",
        rules: {
            ItemCodeName: { required: true, maxlength: 50 },
            ItemName: { required: true },
            Status: { required: true },
            ItemCategoryId: { required: true },
            ItemDescription: { required: true },
            ItemClassId: { required: true },
            IsItAsset: { required: true },
            StockedItems: { required: true },
            IsSerialNumber: { required: true },
            GLCodeIdIncome: { required: true },
            GLCodeIdExpense: { required: true },
            GLCodeIdExpenseNonBillable: { required: true },
            SerialNumber: { maxlength: 50 },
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

    jQuery.validator.addClassRules('srlRequired', {
        required: true
    });

    jQuery.validator.addClassRules('priceSheetCatRequired', {
        required: true
    });
}

function ItemCodesalidationChild() {
    $("#formItemCodesChild").validate({
        ignore: "",
        rules: {
            ItemCodeName: { required: true, maxlength: 50 },
            ItemName: { required: true },
            Status: { required: true },
            ItemCategoryId: { required: true },
            ItemDescription: { required: true },
            ItemClassId: { required: true },
            IsItAsset: { required: true },
            StockedItems: { required: true },
            IsSerialNumber: { required: true },
            GLCodeIdIncome: { required: true },
            GLCodeIdExpense: { required: true },
            GLCodeIdExpenseNonBillable: { required: true },
            SerialNumber: { maxlength: 50 },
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

    jQuery.validator.addClassRules('srlRequired', {
        required: true
    });

    jQuery.validator.addClassRules('priceSheetCatRequired', {
        required: true
    });
}

function PriceCostAppreje(Id, Status, that) {
    if (Id != 0 && Id != undefined) {
        var _url = '/ItemCodes/PriceCostApproveReject';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { id: Id, status: Status },
            success: function (res) {
                if (res.Code == 200) {
                    toastr.success(res.Message, "Success");
                    $(that).closest('tr').remove();
                } else {
                    toastr.error(res.Message, "Error");
                }
            }, or: function (err) {
                toastr.error(err, "Error");
            }
        });
    }
    if (Status == 3) {
        var name = $(that).closest('tr').find('.VendorName').val();
        var id = $(that).closest('tr').find('.VendorId').val();
        vendorddl = document.getElementById('ListOfVendor');
        vendorddl.options[vendorddl.options.length] = new Option(name, id);

        $(that).closest('tr').remove();
    }
}

//function PriceCostApprove(Id) {
//    if (!confirm('Are you sure, you want to Approve ?')) {
//        return;
//    }
//    var statuscode = 2;
//    var _url = '/ItemCodes/PriceCostApproveReject';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        dataType: 'json',
//        data: { id: Id, status: statuscode },
//        success: function (res) {
//            if (res.Code == 200) {
//                toastr.success(res.Message, "Success");
//                location.reload();
//                localStorage.setItem("CurrentTab", "#PriceCostInfo");
//            } else {
//                toastr.error(res.Message, "Error");
//            }
//        }, or: function (err) {
//            toastr.error(err, "Error");
//        }
//    });
//}

//function PriceCostReject(Id) {
//    if (!confirm('Are you sure, you want to Reject ?')) {
//        return;
//    }
//    else {
//        $("#modal-PriceCostAppRej").modal('show');
//        $("#id").val(Id);
//        return;
//    }
//    var statuscode = 3;
//    var _url = '/ItemCodes/PriceCostApproveReject';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        dataType: 'json',
//        data: { id: Id, status: statuscode },
//        success: function (res) {
//            if (res.Code == 200) {
//                toastr.success(res.Message, "Success");
//                location.reload();
//                localStorage.setItem("CurrentTab", "#PriceCostInfo");
//            } else {
//                toastr.error(res.Message, "Error");
//            }
//        }, or: function (err) {
//            toastr.error(err, "Error");
//        }
//    });
//}


$(document).on("change", "#VendorId", function (e) {
    var _url = '/ItemCodes/GetUnitForVendor?vendorId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#UOMforCustomerAndVendorId").empty();
                $("#UOMforCustomerAndVendorId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#UOMforCustomerAndVendorId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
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

function EditPriceCost(obj) {
    var grid = $("#ItemPriceCostGrid").data("kendoGrid"); // Get the Kendo Grid instance
    var row = $(obj).closest("tr"); // Get the closest row
    var dataItem = grid.dataItem(row);
    var uniqueId = dataItem.UniqueId;
    var dataUid = dataItem.uid;
    // Access specific fields from the dataItem
    var object = {
        VendorName: dataItem.VendorName,
        Price: dataItem.Price,
        PriceCostInfoId: dataItem.PriceCostInfoId,
        UnitOfMeasureName: dataItem.UnitOfMeasureName,
        UOMforCustomerAndVendorId: dataItem.UOMforCustomerAndVendorId,
        VendorId: dataItem.VendorId,
        UniqueId: dataItem.UniqueId,
        DataUId: dataItem.DataUId
    };

    var _url = '/ItemCodes/EditPriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { model: object },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel #UniqueId").val(uniqueId);
            $("#StatusModel #GridDataUid").val(dataUid);
            $("#StatusModel .modal-title").html("Edit Price Cost");
            $("#StatusModel .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function DeletePriceCostInfo(obj) {
    if (confirm('Are you sure, you want to delete ?')) {

        var grid = $("#ItemPriceCostGrid").data("kendoGrid");
        var row = $(obj).closest("tr");
        var grid = $("#ItemPriceCostGrid").data("kendoGrid"); // Get the Kendo Grid instance
        var row = $(obj).closest("tr"); // Get the closest row
        var dataItem = grid.dataItem(row);
        var uniqueId = dataItem.UniqueId;
        var dataUid = dataItem.uid;
        var data = {
            VendorName: dataItem.VendorName,
            Price: dataItem.Price,
            PriceCostInfoId: dataItem.PriceCostInfoId,
            UnitOfMeasureName: dataItem.UnitOfMeasureName,
            UOMforCustomerAndVendorId: dataItem.UOMforCustomerAndVendorId,
            VendorId: dataItem.VendorId,
            UniqueId: dataItem.UniqueId,
            DataUId: dataItem.uid,
            Status: "Delete"
        }
        var existingIndex = PriceCost.findIndex(item => item.DataUId === dataUid);
        if (existingIndex !== -1) {
            PriceCost[existingIndex].status = "Delete";
        }
        SaveOrUpdatePriceCost(data);
        grid.removeRow(row);
    }
}

function EditCustomerPriceCostNew(obj) {
    var grid = $("#CustomerPriceSheetGrid").data("kendoGrid"); // Get the Kendo Grid instance
    var row = $(obj).closest("tr"); // Get the closest row
    var dataItem = grid.dataItem(row);
    var uniqueId = dataItem.UniqueId;
    var dataUid = dataItem.uid;

    var object = {
        CustomerName: dataItem.CustomerName,
        Price: dataItem.Price,
        Id: dataItem.Id,
        UnitOfMeasureName: dataItem.UnitOfMeasureName,
        UOMForCustomerAndVendorId: dataItem.UOMForCustomerAndVendorId,
        CustomerId: dataItem.CustomerId,
        UniqueId: dataItem.UniqueId,
        DataUId: dataItem.uid,
        Taxable: dataItem.Taxable
    };
    var _url = '/ItemCodes/EditCustomerPriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { model: object },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel #UniqueId").val(uniqueId);
            $("#StatusModel #GridDataUid").val(dataUid);
            $("#StatusModel .modal-title").html("Edit Price Cost");
            $("#StatusModel .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}


$(document).on("click", "#btnSave", function (e) {
    var txtReason = $("#txtReason").val();
    if (txtReason == "" || txtReason == undefined || txtReason == null) {
        toastr.info("Please enter reject reason.", "Validation");
        return false;
    }
    var Id = $("#id").val();
    var statuscode = 3;
    var _url = '/ItemCodes/PriceCostApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                $("#modal-PriceCostAppRej").modal('hide');
                toastr.success(res.Message, "Success");
                //location.reload();
                //$('#PriceCostInfo').trigger('click');
                location.reload();
                localStorage.setItem("CurrentTab", "#PriceCostInfo");

                $("#txtReason").val("");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-common").modal('hide');
});

//function VendorTaxRateApprove(Id) {
//    if (!confirm('Are you sure, you want to Approve ?')) {
//        return;
//    }
//    var statuscode = 2;
//    var _url = '/ItemCodes/VendorTaxRateApproveReject';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        dataType: 'json',
//        data: { id: Id, status: statuscode },
//        success: function (res) {
//            if (res.Code == 200) {
//                toastr.success(res.Message, "Success");
//                location.reload();
//                localStorage.setItem("CurrentTab", "#VendorTax");
//                $('#VendorTax').trigger('click');
//            } else {
//                toastr.error(res.Message, "Error");
//            }
//        }, or: function (err) {
//            toastr.error(err, "Error");
//        }
//    });
//}

//function VendorTaxRateReject(Id) {
//    if (!confirm('Are you sure, you want to Reject ?')) {
//        return;
//    }
//    else {
//        $("#modal-VendorTaxRateAppRej").modal('show');
//        $("#id").val(Id);
//        return;
//    }
//    var statuscode = 3;
//    var _url = '/ItemCodes/VendorTaxRateApproveReject';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        dataType: 'json',
//        data: { id: Id, status: statuscode },
//        success: function (res) {
//            if (res.Code == 200) {
//                toastr.success(res.Message, "Success");
//                location.reload();
//                localStorage.setItem("CurrentTab", "#VendorTax");
//                $('#VendorTax').trigger('click');
//            } else {
//                toastr.error(res.Message, "Error");
//            }
//        }, or: function (err) {
//            toastr.error(err, "Error");
//        }
//    });
//}

function EditVendorTaxRate(that) {
    indexes = $(that).closest('tr').index();
    var uniqueId = $(that).closest("tr").find(".UniqueId").val()
    var object = {
        Id: $(that).closest("tr").find(".Id").val(),
        VendorId: $(that).closest("tr").find(".VendorId").val(),
        VendorName: $(that).closest("tr").find(".VendorName").val(),
        TaxId: $(that).closest("tr").find(".TaxId").val(),
        TaxName: $(that).closest("tr").find(".TaxName").val(),
        TaxRatePercentage: $(that).closest("tr").find(".TaxRatePercentage").val(),
        UniqueId: $(that).closest("tr").find(".UniqueId").val()
    }
    var _url = '/ItemCodes/EditVendorTaxRate';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { model: object },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel #UniqueId").val(uniqueId);
            $("#StatusModel .modal-title").html("Edit Vendor Tax");
            $("#StatusModel .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function DeleteVendorTaxRate(that) {
    if (confirm('Are you sure, you want to delete ?')) {
        var id = $(that).closest("tr").find(".Id").val();
        if (id == undefined || id == '') {
            return;
        }
        if (id != '' || id != undefined || id != '00000000-0000-0000-0000-000000000000') {
            $(that).closest('.tr-TaxRates').remove();
            //toastr.success("Item Vendor Tax deleted successfully.", "Success");
            return
        }
        //For New History Detail Change Commited
        //var _url = "/ItemCodes/DeleteTaxRatesDetail";
        //$.ajax({
        //    url: _url,
        //    data: { id: id },
        //    success: function (response) {
        //        if (response.Code == 200) {
        //            $(that).closest('.tr-TaxRates').remove();
        //            toastr.success(response.Message, "Success");
        //            /* $("#ItemCodesGrid").data("kendoGrid").dataSource.read();*/
        //        }
        //        else {
        //            toastr.error(response.Message, "Error");
        //        }
        //    },
        //    error: function (jqXHR) {
        //        toastr.error("Internal server error", "Error");
        //    },
        //    complete: function (jqXHR, status) {
        //    }
        //});
    }
}

$(document).on("click", "#btnDone", function (e) {
    var txtReason = $("#txtReasons").val();
    if (txtReason == "" || txtReason == undefined || txtReason == null) {
        toastr.info("Please enter reject reason.", "Validation");
        return false;
    }
    var Id = $("#id").val();
    var statuscode = 3;
    var _url = '/ItemCodes/VendorTaxRateApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                $("#modal-VendorTaxRateAppRej").modal('hide');
                toastr.success(res.Message, "Success");
                //location.reload();
                //$('#VendorTax').trigger('click');
                location.reload();
                localStorage.setItem("CurrentTab", "#VendorTax");
                $("#txtReasons").val("");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-VendorTaxRateAppRej").modal('hide');
});

function getParameterByName(name) {
    name = name.replace(/[\[]/, "\\[").replace(/[\]]/, "\\]");
    var regex = new RegExp("[\\?&]" + name + "=([^&#]*)"), results = regex.exec(location.search);
    return results == null ? "" : decodeURIComponent(results[1].replace(/\+/g, " "));
}


function ItemCatFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ItemCodes/GetItemCategoryFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ItemClassFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ItemCodes/GetItemClassFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ItemDescriptionFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ItemCodes/GetItemDescriptionFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ItemCodeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ItemCodes/GetItemCodeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function GLCodeIncomeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ItemCodes/GetGLCodeIncomeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function GLCodeExpenseFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ItemCodes/GetGLCodeExpenseFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


/////////////////// ADD MORE ITEM - Start //////////////////////

function ddlitemcat(e) {
    $(e).closest('tr').find('.MItemCategoryId').val(e.value);
}
function ddlglexp(e) {
    $(e).closest('tr').find('.MGLCodeIdExpense').val(e.value);
}
function ddlglinc(e) {
    $(e).closest('tr').find('.MGLCodeIdIncome').val(e.value);
}

//$(document).on("click", "#btnAddMoreItem", function (e) {
//    if ($("#ItemCodeName").val() == '') {
//        toastr.info("Please enter itemcode.", "Validation");
//        return;
//    }
//    if ($("#tblMoreItems tr:last .lstEmployee").val() == '') {
//        toastr.info("Please select employee.", "Validation");
//        return;
//    }
//    if ($("#tblMoreItems tr:last .employeeTitle").val() == '') {
//        toastr.info("Please select employee title.", "Validation");
//        return;
//    }
//    if ($("#tblMoreItems tr:last .qty ").val() == '') {
//        toastr.info("Please enter quantity.", "Validation");
//        return;
//    }

//    var ItemId = $("#ItemCodeId").val();
//    var ItemName = $("#ItemCodeName").val();
//    var _url = '/ItemCodes/AddEditMoreItem';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        data: { itemId: ItemId, itemName: ItemName },
//        success: function (result) {
//            $('#tblMoreItems').append(result);
//            //moreitemselect2()
//            window.scrollTo(0, document.body.scrollHeight);
//        },
//        error: function (jqXHR) {
//        },
//        complete: function (jqXHR, status) {
//        }
//    });
//});

function EditMoreItem(that) {
    var ItemId = $("#ItemCodeId").val();
    var Id = $(that).closest('tr').find('.mid').val();
    var index = $(that).closest('tr').index();
    var _url = '/ItemCodes/AddEditMoreItem';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, itemId: ItemId },
        success: function (result) {
            $(that).closest('tr').remove();
            if (index == 0 && $('#tblMoreItems >tbody >tr').length == 0)
                $('#tblMoreItems').append(result);
            else if (index == 0)
                $('#tblMoreItems > tbody > tr').eq(index).before(result);
            else
                $('#tblMoreItems > tbody > tr').eq(index - 1).after(result);
            //moreitemselect2();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};

var DeleteIds = []
function RemoveRowItem(that) {
    if (confirm("Are you sure you want to delete Item?")) {
        var _url = "/ItemCodes/CheckItemDelete";
        var iid = $(that).closest('tr').find('.mid').val();
        $.ajax({
            url: _url,
            data: { Id: iid },
            success: function (res) {
                if (res.Code == 200 && res.Data != null && res.Data != undefined) {
                    $(that).closest('tr').remove();
                    DeleteIds.push(iid);
                    $('.MItemCodeDeleteIds').val(DeleteIds);
                }
                else {
                    toastr.success(res.Message, "Error");
                }
            },
            error: function (err) {
                toastr.error(err, "Error");
            }
        });
    }
}

function RemoveRow(that) {
    $(that).closest('tr').remove();
};

$(document).on("change", "#MItemCategoryId", function (e) {
    var itemCategory = $(e).closest('tr').find("#MItemCategoryId option:selected").text() != '' ? $(e).closest('tr').find("#MItemCategoryId option:selected").text().trim() : '';
    if (itemCategory == 'Employee') {
        $(e).closest('tr').find('.MItemDescriptionTitle').val('');
        $(e).closest('tr').find('.MItemDescription').val('');
        $(e).closest('tr').find('.MItemDescriptionTitle').css('display', 'inline-block');
        $(e).closest('tr').find('.MItemDescription').css('display', 'none');
    }
    else {
        $(e).closest('tr').find('.MItemDescriptionTitle').val('');
        $(e).closest('tr').find('.MItemDescription').val('');
        $(e).closest('tr').find('.MItemDescriptionTitle').css('display', 'none');
        $(e).closest('tr').find('.MItemDescription').css('display', 'inline-block');
    }
});

var itemCategory = $("#MItemCategoryId option:selected").text() != '' ? $("#MItemCategoryId option:selected").text().trim() : '';
if (itemCategory == 'Employee') {
    var hiddenvalue = $('#mhdnItemDescription').val();
    $('.MItemDescriptionTitle').val(hiddenvalue);
    $('.MItemDescription').val(hiddenvalue);
    $('.MItemDescriptionTitle').css('display', 'inline-block');
    $('.MItemDescription').css('display', 'none');
}
else {
    var hiddenvalue = $('#mhdnItemDescription').val();
    $('.MItemDescriptionTitle').val(hiddenvalue);
    $('.MItemDescription').val(hiddenvalue);
    $('.MItemDescriptionTitle').css('display', 'none');
    $('.MItemDescription').css('display', 'inline-block');
}

$(document).on("change", ".MItemDescriptionTitle", function (e) {
    var itemCategory = $("#MItemCategoryId option:selected").text();
    if (itemCategory == 'Employee') {
        $('.MItemDescription').val($('.MItemDescriptionTitle').val());
    }
    else {
        $('.MItemDescription').val($('.MItemDescription').val());
    }

});

$(document).on("focus", ".mglincome", function (e) {
    var $this = $(this);
    // Check if Select2 is already initialized
    if (!$this.data("select2")) {
        $(this).select2({
            placeholder: "-- Select --",
            minimumInputLength: 0,
            dropdownAutoWidth: true,
            dropdownParent: $('#AddMoreItem .modal-content'),
            templateResult: function (option) {
                if (!option.id) {
                    return option.text;
                }
                // Get the parent label from the data attribute
                var parentLabel = $(option.element).data('parent-label');
                var $option = $(
                    '<div style="display: flex; justify-content: space-between;">' +
                    '<span>' + option.text + '</span>' +
                    '<span style="color: #666;">' + parentLabel + '</span>' +
                    '</div>'
                );
                return $option;
            },
            templateSelection: function (option) {
                return option.text;
            }
        });

        $this.select2("open");
    }
});

$(document).on("focus", ".mglexpense", function (e) {
    var $this = $(this);
    // Check if Select2 is already initialized
    if (!$this.data("select2")) {
        $(this).select2({
            placeholder: "-- Select --",
            minimumInputLength: 0,
            dropdownAutoWidth: true,
            dropdownParent: $('#AddMoreItem .modal-content'),
            templateResult: function (option) {
                if (!option.id) {
                    return option.text;
                }
                // Get the parent label from the data attribute
                var parentLabel = $(option.element).data('parent-label');
                var $option = $(
                    '<div style="display: flex; justify-content: space-between;">' +
                    '<span>' + option.text + '</span>' +
                    '<span style="color: #666;">' + parentLabel + '</span>' +
                    '</div>'
                );
                return $option;
            },
            templateSelection: function (option) {
                return option.text;
            }
        });

        $this.select2("open");
    }
});

$(document).on("focus", ".mitemcatid", function (e) {
    var $this = $(this);
    // Check if Select2 is already initialized
    if (!$this.data("select2")) {
        $(this).select2({
            placeholder: "-- Select --",
            minimumInputLength: 0,
            dropdownAutoWidth: true,
            dropdownParent: $('#AddMoreItem .modal-content'),
            templateResult: function (option) {
                if (!option.id) {
                    return option.text;
                }
                // Get the parent label from the data attribute
                var parentLabel = $(option.element).data('parent-label');
                var $option = $(
                    '<div style="display: flex; justify-content: space-between;">' +
                    '<span>' + option.text + '</span>' +
                    '<span style="color: #666;">' + parentLabel + '</span>' +
                    '</div>'
                );
                return $option;
            },
            templateSelection: function (option) {
                return option.text;
            }
        });

        $this.select2("open");
    }
});

//function moreitemselect2() {
//    $("#MGLCodeIdIncome").select2({
//        width: 'resolve',

//    });

//    $("#MGLCodeIdExpense").select2({
//        width: 'resolve',

//        templateSelection: function (option) {
//            return option.text;
//        }
//    });

//    $("#MItemCategoryId").select2({
//        width: 'resolve',
//        templateResult: function (option) {
//            if (!option.id) {
//                return option.text;
//            }
//            // Get the parent label from the data attribute
//            var parentLabel = $(option.element).data('parent-label');
//            var $option = $(
//                '<div style="display: flex; justify-content: space-between;">' +
//                '<span>' + option.text + '</span>' +
//                '<span style="color: #666;">' + parentLabel + '</span>' +
//                '</div>'
//            );
//            return $option;
//        },
//        templateSelection: function (option) {
//            return option.text;
//        }
//    });
//}

/////////////////// ADD MORE ITEM - End //////////////////////

////////////////// Customer Price Sheet //////////////////

$(document).on("click", "#btnAddCustomerPrice", function (e) {
    index = -1;
    var id = $("#ItemCodeId").val();
    var _url = '/ItemCodes/AddCustomerPriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel .modal-title").html("Add Customer Price Cost");
            $("#StatusModel .modal-body").html(result);
            var newId = $(result).find('.UniqueId').val();
            $("#StatusModel #UniqueId").val(newId);
            $("#GridDataUid").val('')
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

$(document).on("click", "#btnAddMoreItem", function (e) {
    index = -1;
    var id = $("#ItemCodeId").val();
    var _url = '/ItemCodes/AddChildItem';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id },
        success: function (result) {
            $("#AddMoreItem").modal('show');
            $("#AddMoreItem .modal-title").html("Add Item Code");
            $("#AddMoreItem .modal-body").html(result);
            $("#AddMoreItem #GLCodeIdIncome").select2({
                dropdownParent: $('#AddMoreItem .modal-content'),
                templateResult: function (option) {
                    if (!option.id) {
                        return option.text;
                    }
                    // Get the parent label from the data attribute
                    var parentLabel = $(option.element).data('parent-label');
                    var $option = $(
                        '<div style="display: flex; justify-content: space-between;">' +
                        '<span>' + option.text + '</span>' +
                        '<span style="color: #666;">' + parentLabel + '</span>' +
                        '</div>'
                    );
                    return $option;
                },
                templateSelection: function (option) {
                    return option.text;
                }
            });

            $("#AddMoreItem #GLCodeIdExpense").select2({
                dropdownParent: $('#AddMoreItem .modal-content'),
                templateResult: function (option) {
                    if (!option.id) {
                        return option.text;
                    }
                    // Get the parent label from the data attribute
                    var parentLabel = $(option.element).data('parent-label');
                    var $option = $(
                        '<div style="display: flex; justify-content: space-between;">' +
                        '<span>' + option.text + '</span>' +
                        '<span style="color: #666;">' + parentLabel + '</span>' +
                        '</div>'
                    );
                    return $option;
                },
                templateSelection: function (option) {
                    return option.text;
                }
            });

            //$("#AddMoreItem #GLCodeIdExpenseNonBillable").select2({
            //    templateResult: function (option) {
            //        if (!option.id) {
            //            return option.text;
            //        }
            //        // Get the parent label from the data attribute
            //        var parentLabel = $(option.element).data('parent-label');
            //        var $option = $(
            //            '<div style="display: flex; justify-content: space-between;">' +
            //            '<span>' + option.text + '</span>' +
            //            '<span style="color: #666;">' + parentLabel + '</span>' +
            //            '</div>'
            //        );
            //        return $option;
            //    },
            //    templateSelection: function (option) {
            //        return option.text;
            //    }
            //});

            $("#AddMoreItem #ItemCategoryId").select2({
                dropdownParent: $('#AddMoreItem .modal-content'),
                templateResult: function (option) {
                    if (!option.id) {
                        return option.text;
                    }
                    var parentLabel = $(option.element).data('parent-label');
                    var $option = $(
                        '<div style="display: flex; justify-content: space-between;">' +
                        '<span>' + option.text + '</span>' +
                        '<span style="color: #666;">' + parentLabel + '</span>' +
                        '</div>'
                    );
                    return $option;
                },
                templateSelection: function (option) {
                    var label = $(option.element).data('selected-label') || '';
                    return $('<span>' + label + '</span>');
                }
            });

            if ($("#AddMoreItem #IsAttachItemToEmployeeTitle").prop("checked") == false) {
                $('#AddMoreItem #EmployeeTitleId').val('');
                $('#AddMoreItem .AttachItemToEmployeeTitle').hide();
            }
            else {
                $('#AddMoreItem .AttachItemToEmployeeTitle').show();
            }

            $("#formItemCodesChild #ItemName").val($("#formItemCodes #ItemName").val());
            $("#formItemCodesChild #ItemDescription").val($("#formItemCodes #ItemDescription").val());
            $("#formItemCodesChild #GLCodeIdExpenseNonBillable").val($("#formItemCodes #GLCodeIdExpenseNonBillable").val());
            $("#formItemCodesChild #ParentItemCodeId").val($("#formItemCodes #ItemCodeId").val());
            let itemName = $('#ItemCodesGridChild td[data-field="ItemName"]').first().text().trim();

            if (itemName !== undefined && itemName !== "") {
                $("#formItemCodesChild #ItemCodeName")
                    .val(itemName)
                    .prop("readonly", true);
            }
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function EditItemCode(id) {
    index = -1;
    //var id = $("#ItemCodeId").val();
    var _url = '/ItemCodes/EditChildItem';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { itemCodeId: id },
        success: function (result) {
            $("#AddMoreItem").modal('show');
            $("#AddMoreItem .modal-title").html("Add Item Code");
            $("#AddMoreItem .modal-body").html(result);
            $("#AddMoreItem #GLCodeIdIncome").select2({
                dropdownParent: $('#AddMoreItem .modal-content'),
                templateResult: function (option) {
                    if (!option.id) {
                        return option.text;
                    }
                    // Get the parent label from the data attribute
                    var parentLabel = $(option.element).data('parent-label');
                    var $option = $(
                        '<div style="display: flex; justify-content: space-between;">' +
                        '<span>' + option.text + '</span>' +
                        '<span style="color: #666;">' + parentLabel + '</span>' +
                        '</div>'
                    );
                    return $option;
                },
                templateSelection: function (option) {
                    return option.text;
                }
            });

            $("#AddMoreItem #GLCodeIdExpense").select2({
                dropdownParent: $('#AddMoreItem .modal-content'),
                templateResult: function (option) {
                    if (!option.id) {
                        return option.text;
                    }
                    // Get the parent label from the data attribute
                    var parentLabel = $(option.element).data('parent-label');
                    var $option = $(
                        '<div style="display: flex; justify-content: space-between;">' +
                        '<span>' + option.text + '</span>' +
                        '<span style="color: #666;">' + parentLabel + '</span>' +
                        '</div>'
                    );
                    return $option;
                },
                templateSelection: function (option) {
                    return option.text;
                }
            });

            $("#AddMoreItem #ItemCategoryId").select2({
                dropdownParent: $('#AddMoreItem .modal-content'),
                templateResult: function (option) {
                    if (!option.id) {
                        return option.text;
                    }
                    // Get the parent label from the data attribute
                    var parentLabel = $(option.element).data('parent-label');
                    var $option = $(
                        '<div style="display: flex; justify-content: space-between;">' +
                        '<span>' + option.text + '</span>' +
                        '<span style="color: #666;">' + parentLabel + '</span>' +
                        '</div>'
                    );
                    return $option;
                },
                templateSelection: function (option) {
                    var label = $(option.element).data('selected-label') || '';
                    return $('<span>' + label + '</span>');
                }
            });

            if ($("#AddMoreItem #IsAttachItemToEmployeeTitle").prop("checked") == false) {
                $('#AddMoreItem #EmployeeTitleId').val('');
                $('#AddMoreItem .AttachItemToEmployeeTitle').hide();
            }
            else {
                $('#AddMoreItem .AttachItemToEmployeeTitle').show();
            }
            let itemName = $('#ItemCodesGridChild td[data-field="ItemName"]').first().text().trim();

            if (itemName !== undefined && itemName !== "") {
                $("#formItemCodesChild #ItemCodeName")
                    .val(itemName)
                    .prop("readonly", true);
            }
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

$(document).on("submit", "#formCustomerPriceCost", function (e) {
    CustomerPriceCostValidation();
    e.preventDefault();

    var obj = {
        Id: $("#Id").val(),
        CustomerPriceSheetId: $("#CustomerPriceSheetId").val(),
        ItemCodeId: $("#ItemCodeId").val(),
        UniqueId: $("#UniqueId").val(),
        CustomerId: $("#CustomerId").val(),
        UOMForCustomerAndVendorId: $("#UOMForCustomerAndVendorId").val(),
        Price: $("#Price").val(),
        Taxable: $("#Taxable").val(),
        CustomerName: $('#CustomerId option:selected').text(),
        UnitOfMeasureName: $('#UOMForCustomerAndVendorId option:selected').text(),
        ApprovedStatus: $("#ApprovedStatus").val(),
        ApprovedStatusText: $("#ApprovedStatusText").val(),
        Status: "AddOrUpdate",
        DataUId: $("#dataUid").val(),
        AddEditAction: $("#AddEditAction").val()
    };

    var CustomerText = obj.CustomerName;
    var uomselectedText = obj.UnitOfMeasureName;
    var dataUId = $("#dataUid").val();

    // Check for duplicates in the local array
    var isDuplicate = CustomerPriceCost.some(function (record) {
        return (
            record.CustomerName === CustomerText &&
            record.UnitOfMeasureName === uomselectedText &&
            record.DataUId !== dataUId
        );
    });

    if (isDuplicate) {
        toastr.info('This Customer and UOM record already exists!', 'Validation');
        return false;
    }

    // Check for duplicates via AJAX
    CustomerPriceCostDuplicateCheck(obj, function (ajaxDuplicate) {
        if (ajaxDuplicate) {
            toastr.info('This Customer and UOM record already exists!', 'Validation');
            return false;
        }

        // If no duplicates, proceed with the logic
        var grid = $("#CustomerPriceSheetGrid").data("kendoGrid");
        var row = grid.tbody.find("tr[data-uid='" + $("#GridDataUid").val() + "']");

        if (row.length > 0) {
            var existingIndex = CustomerPriceCost.findIndex(item => item.UniqueId === obj.UniqueId);
            if (existingIndex != -1) {
                CustomerPriceCost.splice(existingIndex, 1);
            }
            obj.DataUId = $("#GridDataUid").val();

            CustomerPriceCost.push(obj);
            var dataItem = grid.dataItem(row);
            CustomerItemPriceGridUpdate(dataItem, obj, grid);
        } else {
            var addedRow = grid.dataSource.add(obj);
            obj.DataUId = addedRow.uid;
            CustomerPriceCost.push(obj);
            grid.dataSource.sync();
        }

        SaveOrUpdateCustomerPriceCost(obj);
        $("#GridDataUid").val('');
        $("#StatusModel").modal('hide');
    });

    return false;
});


function CustomerItemPriceGridUpdate(dataItem, obj, grid) {

    dataItem.Id = obj.Id;
    dataItem.UnitOfMeasureName = obj.UnitOfMeasureName;
    dataItem.UOMForCustomerAndVendorId = obj.UOMForCustomerAndVendorId;
    dataItem.CustomerId = obj.CustomerId;
    dataItem.Price = obj.Price;
    dataItem.Taxable = obj.Taxable;
    dataItem.ApprovedStatus = obj.ApprovedStatus;
    dataItem.CustomerName = obj.CustomerName;
    grid.dataSource.sync();
    return dataItem;
}
function CustomerPriceCostValidation() {
    $("#formCustomerPriceCost").validate({
        rules: {
            CustomerId: { required: true },
            UOMForCustomerAndVendorId: { required: true },
            Price: { required: true, min: 1 }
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

$(document).on("change", "#CustomerId", function (e) {
    var _url = '/ItemCodes/GetUnitForCustomer?customerId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#UOMForCustomerAndVendorId").empty();
                $("#UOMForCustomerAndVendorId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#UOMForCustomerAndVendorId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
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


function EditCustomerPriceCost(that) {
    index = $(that).closest('tr').index();
    var uniqueId = $(that).closest("tr").find(".UniqueId").val()
    var object = {
        CustomerName: $(that).closest("tr").find(".CustomerName").val(),
        Price: $(that).closest("tr").find(".Price").val(),
        Id: $(that).closest("tr").find(".PriceCostInfoId").val(),
        UnitOfMeasureName: $(that).closest("tr").find(".UnitOfMeasureName").val(),
        UOMforCustomerAndVendorId: $(that).closest("tr").find(".UOMforCustomerAndVendorId").val(),
        CustomerId: $(that).closest("tr").find(".CustomerId").val(),
        UniqueId: $(that).closest("tr").find(".UniqueId").val()
    }
    var _url = '/ItemCodes/EditCustomerPriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { model: object },
        success: function (result) {
            $("#StatusModel").modal('show');
            $("#StatusModel #UniqueId").val(uniqueId);
            $("#StatusModel .modal-title").html("Edit Price Cost");
            $("#StatusModel .modal-body").html(result);

        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function DeleteCustomerPriceCostInfo(obj) {
    if (confirm('Are you sure, you want to delete ?')) {

        var grid = $("#CustomerPriceSheetGrid").data("kendoGrid"); // Get the Kendo Grid instance
        var row = $(obj).closest("tr"); // Get the closest row
        var dataItem = grid.dataItem(row);

        var data = {
            CustomerName: dataItem.CustomerName,
            Price: dataItem.Price,
            Id: dataItem.Id,
            UnitOfMeasureName: dataItem.UnitOfMeasureName,
            UOMForCustomerAndVendorId: dataItem.UOMForCustomerAndVendorId,
            CustomerId: dataItem.CustomerId,
            UniqueId: dataItem.UniqueId,
            DataUId: dataItem.uid,
            Status: "Delete"

        };
        var existingIndex = CustomerPriceCost.findIndex(item => item.DataUId === UniqueId);
        if (existingIndex !== -1) {
            CustomerPriceCost.splice(existingIndex, 1);
        }
        SaveOrUpdateCustomerPriceCost(data);
        grid.removeRow(row);
    }
}
function SaveOrUpdatePriceCost(obj) {
    var model = {
        VendorId: obj.VendorId,
        UOMforCustomerAndVendorId: obj.UOMforCustomerAndVendorId,
        PriceCostInfoId: obj.PriceCostInfoId,
        ItemCodeId: obj.ItemCodeId,
        ApprovedStatus: obj.ApprovedStatus,
        ApprovedStatusText: obj.ApprovedStatusText,
        UniqueId: obj.UniqueId,
        Price: obj.Price,
        DataUId: obj.DataUId,
        Status: obj.Status,
    };
    var _url = '/ItemCodes/SaveOrUpdatePriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        async: false,
        data: { request: model },
        success: function (result) {

            $("#ItemPriceCostInfos_" + model.UniqueId).remove()
            $("#tblPriceCost tbody").append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}


function SaveOrUpdateCustomerPriceCost(obj) {

    var model = {
        Id: obj.Id,
        CustomerPriceSheetId: obj.CustomerPriceSheetId,
        UniqueId: obj.UniqueId,
        ItemCodeId: obj.ItemCodeId,
        ApprovedStatus: obj.ApprovedStatus,
        ApprovedStatusText: obj.ApprovedStatusText,
        CustomerId: obj.CustomerId,
        UOMForCustomerAndVendorId: obj.UOMForCustomerAndVendorId,
        Price: obj.Price,
        Taxable: obj.Taxable,
        DataUId: obj.DataUId,
        Status: obj.Status,
        AddEditAction: obj.AddEditAction,
    };
    var _url = '/ItemCodes/SaveOrUpdateCustomerPriceCost';
    $.ajax({
        url: _url,
        type: 'POST',
        async: false,
        data: { request: model },
        success: function (result) {

            $("#CustomerItemPriceCostInfos_" + obj.UniqueId).remove()
            $("#tblCustomerPriceCost tbody").append(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}
function CustomerPriceCostDuplicateCheck(obj, callback) {
    var _url = '/ItemCodes/CustomerPriceCostDuplicateCheck?ItemCodeId=' + obj.ItemCodeId +
        "&uOMForCustomerAndVendorId=" + obj.UOMForCustomerAndVendorId +
        "&itemCodeId=" + obj.ItemCodeId +
        "&customerId=" + obj.CustomerId;

    $.ajax({
        url: _url,
        type: 'POST',
        async: true,
        success: function (result) {
            callback(result.Data); // Pass the result to the callback
        },
        error: function (jqXHR) {
            console.error("Error in AJAX request:", jqXHR);
            callback(false); // Default to not duplicate on error
        }
    });
}
function GetPriceCostInfoList() {

    return {
        ItemCodeId: $("#ItemCodeId").val(),
        PriceCostInfoList: PriceCost,

    }
}
function GetCustomerPriceSheet() {

    return {
        ItemCodeId: $("#ItemCodeId").val(),
        CustomerPriceSheet: CustomerPriceCost,


    }
}
function SetTimeOut(gridName) {

    setTimeout(function () {
        kendo.resize($("#" + gridName));
    }, 200)
}


$(document).on("click", "#PriceCostInfo", function (e) {

    SetTimeOut("ItemPriceCostGrid");
});
$(document).on("click", "#CustomerPriceCostInfo", function (e) {

    SetTimeOut("CustomerPriceSheetGrid");
});


$('#btnImportItemCode').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/ItemCodes/UploadExcel";
    formData = new FormData();
    formData.append("files", $('#FileUpload')[0].files[0]);
    $.ajax({
        url: url,
        type: "POST",
        data: formData,
        cache: false,
        contentType: false, // Not to set any content header  
        processData: false, // Not to process data                                 
        success: function (res) {
            if (res.Code == 200) {

                if (res.Data && res.Data.length > 0) {
                    let html = '';
                    html += '<table style="display: block;height: 500px;overflow: scroll;" id="tblInvalidImportInputs" class="table" cellpadding="0" cellspacing="0">' +
                        '<thead><tr>' +
                        '<th style="width:150px">Item Category</th>' +
                        '<th style="width:150px">Item Class</th>' +
                        '<th style="width:150px">Item Code</th>' +
                        '<th style="width:150px">Item Description</th>' +
                        '<th style="width:150px">GLCode Income</th>' +
                        '<th style="width:150px">GLName Income</th>' +
                        '<th style="width:150px">GLCode Expense</th>' +
                        '<th style="width:150px">GLName Expense</th>' +
                        '<th style="width:150px">Status</th>' +
                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<td>' + res.Data[i].ItemCategoryName + '</td>';
                        html += '<td>' + res.Data[i].ItemClassName + '</td>';
                        html += '<td>' + res.Data[i].ItemCodeName + '</td>';
                        html += '<td>' + res.Data[i].ItemDescription + '</td>';
                        html += '<td>' + res.Data[i].GLCodeInc + '</td>';
                        html += '<td>' + res.Data[i].GLNameInc + '</td>';
                        html += '<td>' + res.Data[i].GLCodeExp + '</td>';
                        html += '<td>' + res.Data[i].GLNameExp + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#ItemTbl .modal-body").html(html);
                    $("#ItemTbl").modal('show');
                }

                $("#ItemCodesGrid").data("kendoGrid").dataSource.read();
                $('#FileUpload').val('');
                toastr.success(res.Message, "Success");
                //window.location.reload();
            } else if (res.Code == 400) {
                toastr.info(res.Message, "Validation");
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        Errors: function () {
            toastr.success("Server get error response.", "Success");
        }
    });

});

function ExportItemCodeAllPages() {
    var request = GetGridDataSourceRequest("ItemCodesGrid");
    var dataSource = $("#ItemCodesGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ItemCodes/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}
function AllDelete() {
    var idSArr = [];
    var grid = $("#ItemCodesGrid").data("kendoGrid");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {


        if (!confirm('Are you sure, you want to Delete ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/ItemCodes/AllDelete',
                data: { ids: idSArr },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        CommonGridRefresh();
                        toastr.success(res.Message, "Success");

                    } else if (res.Code == 300) {
                        CommonGridRefresh();
                        toastr.info(res.Message, "Info");

                    } else if (res.Code == 424) {
                        CommonGridRefresh();
                        toastr.error(res.Message, "Error");
                    }
                    else {
                        CommonGridRefresh();
                        toastr.error(res.Message, "Error");
                    }
                    $('.checkAllJTList').prop('checked', false);

                },
                error: function () {
                    /*toastr.error("Error while inserting data", "Error");*/
                }
            });
            return false;
        }
    }
    else {
        toastr.info("Please select at least one ItemCode.", "Validation");
    }
}