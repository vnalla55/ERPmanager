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

$(document).ready(function () {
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

    $("#GLCodeExpenseNonBillable").select2({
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
$(document).ready(function () {

    // Initialize validation rules when the document is ready
    InitItemValidation();

    $(document).on("submit", "#formItems", function (e) {
        e.preventDefault(); // Prevent default form submission

        // Validate GL Code selection
        if ($("#ListOfGLCodeBillable").val() && $("#ListOfGLCodeExpense").val()) {
            toastr.error("Please select only one GL Code!", "Error");
            return false;
        }

        // Ensure correct Item Description based on Item Category
        var itemCategory = $("#ItemCategoryId option:selected").text()?.trim() || '';
        if (itemCategory === 'Employee') {
            $('.ItemDescription').val($('.ItemDescriptionTitle').val());
        }

        // Check if form is valid before submission
        if (!$("#formItems").valid()) {
            toastr.warning("Please fill in all required fields correctly.", "Validation Warning");
            return false;
        }

        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    toastr.warning("Please ensure all required fields are filled.", "Validation Warning");
                    return false;
                }
            },
            success: function (res) {
                if (res.Code === 200) {
                    toastr.success(res.Message, "Success");
                    setTimeout(function () {
                        window.location.href = "/Item/Index"; // Redirect after success
                    }, 2000);
                } else {
                    toastr.error(res.Message || "An error occurred while processing.", "Error");
                }
            },
            error: function () {
                toastr.error("Server encountered an error.", "Error");
            }
        });

        return false;
    });
});

/**
 * Initialize jQuery validation rules
 */
function InitItemValidation() {
    $("#formItems").validate({
        ignore: "",
        rules: {
            ItemName: { required: true, maxlength: 50 },
            SerialNumber: { required: true },
            StockedItems: { required: true },
            ItemDescription: { required: true },
            AttachToCustomerRate: { required: true },
            IsTaxable: { required: true },
            GLCodeIdIncome: {
                required: function () {
                    return $("#ListOfGLCodeNonBillable").val() ? false : true;
                }
            },
            GLCodeExpenseNonBillable: {
                required: function () {
                    return $("#ListOfGLCodeBillable").val() ? false : true;
                }
            },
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
}
