var index = 0;
var indexes = 0;
var PriceCost = [];
var CustomerPriceCost = [];

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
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

function SearchItemCode() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ItemGrid").data("kendoGrid").dataSource.page(1);
    }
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

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchItemCode();
    }
});


function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}


$(document).on("submit", "#formPriceCost", async function (e) {
    PriceCostValidation();
    e.preventDefault();
    var form = $(this);

    if (!form.valid()) {
        return false;
    }
    debugger;
    var obj = {
        VendorId: $("#VendorId").val(),
        UOMforCustomerAndVendorId: $("#UOMforCustomerAndVendorId").val(),
        PriceCostInfoId: $("#PriceCostInfoId").val(),
        ItemCodeId: $("#Id").val(),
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
    (async function () {
        debugger;
        const isDup = await checkDuplicate(obj);
        if (!isDup) {
           
          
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
        }
    })();

});


async function checkDuplicate(obj) {
    var isDuplicate = false;
    debugger;
    isDuplicate = PriceCost.some(existingObj =>
        existingObj.VendorId.toString() == obj.VendorId &&
        existingObj.UOMforCustomerAndVendorId?.toLowerCase() == obj.UOMforCustomerAndVendorId?.toLowerCase() &&
        existingObj.Status == "TempDelete" &&
        existingObj.DataUId != obj.DataUId
    );
    if (!isDuplicate)
    {
        isDuplicate = PriceCost.some(existingObj =>
            existingObj.VendorId.toString() === obj.VendorId &&
            existingObj.UOMforCustomerAndVendorId?.toLowerCase() === obj.UOMforCustomerAndVendorId?.toLowerCase() &&
            existingObj.DataUId !== obj.DataUId
        );
        if (isDuplicate) {
            toastr.info('This Vendor and UOM record already exists!', 'Validation');
            return true;
        }
        var isDuplicate = await checkDuplicateAndProcess(obj);
        if (isDuplicate) {
            toastr.info('This Vendor and UOM record already exists!', 'Validation');
            return true;
        }
    }
    else
    {
        for (let i = PriceCost.length - 1; i >= 0; i--) {
            if (PriceCost[i].VendorId.toString() === obj.VendorId &&
                PriceCost[i].UOMforCustomerAndVendorId.toLowerCase() === obj.UOMforCustomerAndVendorId.toLowerCase() &&
                PriceCost[i].Status === "TempDelete" &&
                PriceCost[i].DataUId !== obj.DataUId) {
                PriceCost.splice(i, 1);
                isDuplicate = false;
            }
        }
    }
    
    return isDuplicate;
}

async function checkDuplicateAndProcess(obj) {
    var isDuplicate = false;
    var _url = '/Item/ItemPriceConstDuplicateCheck?ItemCodeId=' + obj.ItemCodeId +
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
        },
        Errors: function () {
            toastr.success("Server get error response.", "Success");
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
    var txtReason = $("#txtReason").val();
    var status = parseInt($("#statusCode").val());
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

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ItemGrid");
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
//function onGridDataBound(e) {
//    var grid = e.sender;
//    grid.refresh();
//}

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