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

function ViewVendor(id, ItemCodeId) {
    window.location.href = "ViewVendor?vendorId=" + id + "&itemCodeId=" + ItemCodeId;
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
        debugger;
        SaveOrUpdatePriceCost(data);
        var data1 = {
            VendorName: dataItem.VendorName,
            Price:dataItem.Price,
            PriceCostInfoId: dataItem.PriceCostInfoId,
            UnitOfMeasureName: dataItem.UnitOfMeasureName,
            UOMforCustomerAndVendorId: dataItem.UOMforCustomerAndVendorId,
            VendorId:dataItem.VendorId,
            UniqueId:dataItem.UniqueId,
            DataUId: dataItem.uid,
            Status: "TempDelete"
        }
        PriceCost.push(data1)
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

$(document).on("submit", "#formCustomerPriceCost", function (e) {
    CustomerPriceCostValidation();
    e.preventDefault();

    var obj = {
        Id: $("#formCustomerPriceCost").find("#Id").val(),
        CustomerPriceSheetId: $("#CustomerPriceSheetId").val(),
        ItemCodeId: $("#Id").val(),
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
    debugger;
    // Check for duplicates in the local array
    var isDuplicate = CustomerPriceCost.some(function (record) {
        return (
            record.CustomerName.toLowerCase() === CustomerText.toLowerCase() &&
            record.UnitOfMeasureName.toLowerCase() === uomselectedText.toLowerCase() &&
            record.DataUId !== dataUId &&
            record.Status == "TempDelete"
        );
    });
    if (!isDuplicate) {

        isDuplicate = CustomerPriceCost.some(function (record) {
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
            SaveCustomerPriceCostObj(obj);


        });
    } else
    {
        const index = CustomerPriceCost.findIndex(record =>
            record.CustomerName.toLowerCase() === CustomerText.toLowerCase() &&
            record.UnitOfMeasureName.toLowerCase() === uomselectedText.toLowerCase() &&
            record.DataUId !== dataUId &&
            record.Status === "TempDelete"
        );

        if (index !== -1) {
            CustomerPriceCost.splice(index, 1); // Remove the found record
        }
        SaveCustomerPriceCostObj(obj)
    }
    return false;
});
function SaveCustomerPriceCostObj(obj) {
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
}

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

        var existingIndex = CustomerPriceCost.findIndex(item => item.DataUId === dataItem.UniqueId);
        if (existingIndex !== -1) {
            CustomerPriceCost.splice(existingIndex, 1);
        }
        var data1 = {
            CustomerName: dataItem.CustomerName,
            Price: dataItem.Price,
            Id: dataItem.Id,
            UnitOfMeasureName: dataItem.UnitOfMeasureName,
            UOMForCustomerAndVendorId: dataItem.UOMForCustomerAndVendorId,
            CustomerId: dataItem.CustomerId,
            UniqueId: dataItem.UniqueId,
            DataUId: dataItem.uid,
            Status: "TempDelete"

        };
        CustomerPriceCost.push(data1);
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
    var _url = '/Item/CustomerPriceCostDuplicateCheck?id=' + obj.Id +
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
        ItemCodeId: $("#Id").val(),
        PriceCostInfoList: PriceCost,

    }
}
function GetCustomerPriceSheet() {

    return {
        ItemCodeId: $("#Id").val(),
        CustomerPriceSheet: CustomerPriceCost,


    }
}
function SetTimeOut(gridName) {

    setTimeout(function () {
        kendo.resize($("#" + gridName));
    }, 200)
}
