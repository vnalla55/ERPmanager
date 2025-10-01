//var index = 0;
var indexes = 0;
var deleteUomArray = [];

$(document).ready(function () {

    $(document).on("change", "#columnVendorRates", function (e) {
        var grid = $("#VendorItemUOMGrid").data("kendoGrid");
        var ColumnName = $("#columnVendorRates").val();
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
        if (findValueInArray("Unit of Measure", ColumnName)) {
            grid.showColumn("UnitOfMeasureName");
        }
        else {
            grid.hideColumn("UnitOfMeasureName");
        }
        if (findValueInArray("Price ($)", ColumnName)) {
            grid.showColumn("Price");
        }
        else {
            grid.hideColumn("Price");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });

    $(document).on("change", "#ColumnVendorBillsGrid", function (e) {
        var grid = $("#VendorPOInvoicesListGrid").data("kendoGrid");
        var ColumnName = $("#ColumnVendorBillsGrid").val();
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("Bill #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("Bill Amount ($)", ColumnName)) {
            grid.showColumn("InvoiceAmount");
        }
        else {
            grid.hideColumn("InvoiceAmount");
        }
        if (findValueInArray("Bill Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("Receipt Date", ColumnName)) {
            grid.showColumn("ReceiptDate");
        }
        else {
            grid.hideColumn("ReceiptDate");
        }
        if (findValueInArray("Clear Date", ColumnName)) {
            grid.showColumn("ClearDate");
        }
        else {
            grid.hideColumn("ClearDate");
        }
        if (findValueInArray("Payment Method", ColumnName)) {
            grid.showColumn("PaymentMethod");
        }
        else {
            grid.hideColumn("PaymentMethod");
        }
        if (findValueInArray("Bill Status", ColumnName)) {
            grid.showColumn("InvoiceApprovedStatus");
        }
        else {
            grid.hideColumn("InvoiceApprovedStatus");
        }
    });

    $(document).on("submit", "#formItemTax", function (e) {
        VendorTaxValidation();
        e.preventDefault();

        //var vendorId = $("#Id").val();

        var taxSelect = document.getElementById("TaxId");
        var taxSelectedText = taxSelect.options[taxSelect.selectedIndex].text;

        var itemSelect = document.getElementById("ItemCodeId");
        var itemText = itemSelect.options[itemSelect.selectedIndex].text;
        var uniqueId = $("#AddItemTaxPopUp #UniqueId").val();

        var IsDupRec = false;
        $('#tblItemTaxDetail > tbody > tr').each(function () {
            var compare_row_val1 = $(this).find(".ItemNametx").text();
            var compare_row_val2 = $(this).find(".TaxNametx").text();
            var uniqueId1 = $(this).find(".hdnUniqueIdtx").text();
            if (itemText == compare_row_val1 && taxSelectedText == compare_row_val2 && uniqueId1 != uniqueId) {
                toastr.info('This Item and Tax record already exists!', 'Validation');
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
                    return true;
                }
            },
            success: function (res) {
                if (res != undefined && res.Code == 200 && res.Data != null) {
                    //var html = "";
                    //if ($(parseInt(vendorId)) > 0)
                    var html = "<tr><td class='ItemNametx'>" + res.Data.ItemName + "</td><td class='TaxNametx'>" + res.Data.TaxName + "</td><td class='text-right txPercent'>" + res.Data.TaxPercentage.toFixed(3) + "</td><td class='text-center'><a href='#' onclick='EditVendorTaxRate(this)' title='Edit' class='grid-icon cursor-pointer'><i class='far fa-edit'></i></a><a href='#' onclick='DeleteVendorTaxRate(this,`" + res.Data.Id + "`)' title='Delete' class='grid-icon cursor-pointer'><i class='fas fa-trash-alt'></i></a></td><td class='d-none hdnIdtx'>" + res.Data.Id + "</td><td class='d-none hdnVendorIdtx'>" + res.Data.VendorId + "</td><td class='d-none hdnItemCodeIdtx'>" + res.Data.ItemCodeId + "</td><td class='d-none hdnTaxIdtx'>" + res.Data.TaxId + "</td><td class='d-none hdnUniqueIdtx'>" + res.Data.UniqueId + "</td></tr>";
                    //else
                    //    html = "<tr><td>" + res.Data.ItemName + "</td><td>" + res.Data.TaxName + "</td><td class='text-right txPercent'>" + res.Data.TaxPercentage + "</td><td></td><td class='d-none hdnVendorIdtx'>" + res.Data.VendorId + "</td><td class='d-none hdnItemCodeIdtx'>" + res.Data.ItemCodeId + "</td><td class='d-none hdnTaxIdtx'>" + res.Data.TaxId +"</td></tr>";
                    //$("#tblItemTaxDetail tbody").prepend(html);
                    //$("#AddItemTaxPopUp").modal('hide');
                    if (indexes != -1) {
                        if (indexes == 0) {
                            $("#tblItemTaxDetail > tbody > tr").eq(0).remove();
                            $("#tblItemTaxDetail > tbody").prepend(html);
                            indexes = 0;
                        }
                        else {
                            $("#tblItemTaxDetail tr").eq(indexes + 1).remove();
                            $('#tblItemTaxDetail > tbody > tr').eq(indexes - 1).after(html);
                        }
                    }
                    else {
                        $('#tblItemTaxDetail > tbody').append(html);
                    }
                    $("#AddItemTaxPopUp #UniqueId").val('');
                    $("#AddItemTaxPopUp").modal('hide');
                }
                else {
                    toastr.error(res.Message, 'Error');
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Error");
            }
        });
        return false;
    });

    //$(document).on("submit", "#formVendorPriceCost", function (e) {
    //    VendorUOMPriceValidation();
    //    e.preventDefault();

    //    var vendorId = $("#Id").val();

    //    var itemSelect = document.getElementById("ItemCodeId");
    //    var itemText = itemSelect.options[itemSelect.selectedIndex].text;
    //    var uomSelect = document.getElementById("UOMforCustomerAndVendorId");
    //    var uomselectedText = uomSelect.options[uomSelect.selectedIndex].text;

    //    var uniqueId = $("#AddUOMPopUp #UniqueId").val();

    //    var IsDupRec = false;
    //    $('#tblvendorItemUOMDetail > tbody > tr').each(function () {
    //        var itemdesc = $(this).find(".ItemDescription").text();
    //        var uom = $(this).find(".UnitOfMeasureName").text();
    //        var uniqueId1 = $(this).find(".hdnUniqueId").text();
    //        if (itemText == itemdesc && uomselectedText == uom && uniqueId1 != uniqueId) {
    //            toastr.info('This Item and UOM record already exists!', 'Validation');
    //            IsDupRec = true;
    //        }
    //    });
    //    if (IsDupRec)
    //        return false;

    //    var form = $(this);
    //    form.ajaxSubmit({
    //        beforeSubmit: function (arr, $form, options) {
    //            if (!form.valid()) {
    //                return false;
    //            }
    //            else {
    //                return true;
    //            }
    //        },
    //        success: function (res) {
    //            if (res != undefined && res.Code == 200 && res.Data != null) {
    //                //var html = "";
    //                var html = "<tr><td class='ItemCodeName'>" + res.Data.ItemCodeName + "</td><td class='ItemDescription'>" + res.Data.ItemDescription + "</td><td class='ItemCategoryName'>" + res.Data.ItemCategoryName + "</td><td class='ItemClassName'>" + res.Data.ItemClassName + "</td><td class='UnitOfMeasureName'>" + res.Data.UnitOfMeasureName + "</td><td class='hdnPrice'>" + res.Data.Price.toFixed(2) + "</td><td>" + res.Data.ApprovedStatusText + "</td><td class='text-center'><a href='#' onclick='EditPriceCost(this)' title='Edit' class='grid-icon cursor-pointer'><i class='far fa-edit'></i></a></td><td class='d-none hdnPriceCostInfoId'>" + res.Data.PriceCostInfoId + "</td><td class='d-none hdnVendorId'>" + res.Data.VendorId + "</td><td class='d-none hdnItemCodeId'>" + res.Data.ItemCodeId + "</td><td class='d-none hdnUOMId'>" + res.Data.UOMId + "</td><td class='d-none hdnUniqueId'>" + res.Data.UniqueId+"</td></tr>";
    //                //$("#tblvendorItemUOMDetail tbody").prepend(html);
    //                //$("#AddUOMPopUp").modal('hide');
    //                if (index != -1) {
    //                    if (index == 0) {
    //                        $("#tblvendorItemUOMDetail > tbody > tr").eq(0).remove();
    //                        $("#tblvendorItemUOMDetail > tbody").prepend(html);
    //                        index = 0;
    //                    }
    //                    else {
    //                        $("#tblvendorItemUOMDetail tr").eq(index + 1).remove();
    //                        $('#tblvendorItemUOMDetail > tbody > tr').eq(index - 1).after(html);
    //                    }
    //                }
    //                else {
    //                    $('#tblvendorItemUOMDetail > tbody').append(html);
    //                }
    //                $("#AddUOMPopUp #UniqueId").val('');
    //                $("#AddUOMPopUp").modal('hide');

    //            }
    //            else {
    //                toastr.error(res.Message, 'Error');
    //            }
    //        },
    //        Errors: function () {
    //            toastr.success("Server get error response.", "Error");
    //        }
    //    });
    //    return false;
    //});


    //$(document).on("click", ".AddUOM", function (e) {
    //    index = -1;
    //    var vendorId = $('#Id').val();
    //    var _url = '/ManageVender/AddPriceCost';
    //    $.ajax({
    //        url: _url,
    //        type: 'POST',
    //        data: { vendorId: vendorId },
    //        success: function (result) {
    //            $("#AddUOMPopUp").modal('show');
    //            $("#AddUOMPopUp .modal-title").html("Add Price Cost");
    //            $("#AddUOMPopUp .modal-body").html(result);
    //        },
    //        error: function (jqXHR) {
    //        },
    //        complete: function (jqXHR, status) {
    //        }
    //    });
    //});

    $(document).on("click", ".AddTax", function (e) {
        indexes = -1;
        var vendorId = $('#Id').val();
        var _url = '/ManageVendor/AddItemTax';
        $.ajax({
            url: _url,
            type: 'POST',
            data: { vendorId: vendorId },
            success: function (result) {
                $("#AddItemTaxPopUp").modal('show');
                $("#AddItemTaxPopUp .modal-title").html("Add Item Tax");
                $("#AddItemTaxPopUp .modal-body").html(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("change", "#PaymentCycleId", function (e) {
        var paymentTerm = $(this).val();
        if (paymentTerm != undefined && paymentTerm == "-1") {
            var vendorId = $("#Id").val();
            var _url = '/ManageVendor/AddPaymentTerm';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { vendorId: vendorId },
                success: function (result) {
                    $("#PaymentTermPopUp").modal('show');
                    $("#PaymentTermPopUp .modal-title").html("Add Payment Term");
                    $("#PaymentTermPopUp .modal-body").html(result);
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
        var pkVendorId = $("#Id").val();
        if (pkVendorId > 0) // Edit Mode
        {
            var _url = '/ManageVendor/GetVendorFinancialSetting';
            $.ajax({
                url: _url,
                type: 'Get',
                data: { paymentCycleId: paymentTerm },
                success: function (res) {
                    if (res.Code == 200 && res.Data != undefined && !Array.isArray(res.Data)) {
                        //if (res.Data[0].PaymentCycleId == "00000000-0000-0000-0000-000000000000") {
                        //if (res.Data[0].PaymentCycleId != "00000000-0000-0000-0000-000000000000") {
                        //var selPtText = $('#PaymentCycleId option:selected').text().trim();
                        var selPtText = res.Data;
                        var divid = "div-" + selPtText;
                        var tableid = "tblUOM-" + selPtText;
                        var btnId = "btnAdd-" + selPtText;
                        var html = "";
                        html += "<div class='text-right mb-2 divbtnAdd' id=" + divid + "><a id=" + btnId + " class='btn btn-dark btn-sm ptp3 pbp3' onclick='AddUOMRow(\"" + tableid + "\",\"" + selPtText + "\" )' >Add</a></div>";
                        html += "<table id=" + tableid + " class='table table-bordered table-style text-nowrap mbp0'><thead><tr><th class='text-left' width='50%'>UOM Type</th><th class='text-left' width='30%'>No Of UOM</th><th class='text-center' width='20%'>Action</th></tr></thead><tbody>";
                        html += "</tbody></table>";

                        $("#divUOMTables .divbtnAdd").addClass("d-none");
                        $("#divUOMTables .table").hide();

                        if ($("#divUOMTables " + "#" + tableid).length > 0) {
                            $("#divUOMTables " + "#" + divid).removeClass("d-none");
                            $("#divUOMTables " + "#" + tableid).show();
                        }
                        else {
                            $("#divUOMTables").append(html);
                        }
                    }
                    else {
                        var divId = "div-" + res.Data[0].PaymentCycleId;
                        var tableid = "tblUOM-" + res.Data[0].PaymentCycleId;
                        var btnId = "btnAdd-" + res.Data[0].PaymentCycleId;
                        var UOMddlId = $("#" + tableid + " tbody tr").length;
                        var ddlid = "ddlUOM-" + res.Data[0].PaymentCycleId + "-" + parseInt(UOMddlId + 1);
                        var html = "";
                        html += "<div class='text-right mb-2 divbtnAdd' id=" + divId + "><a id=" + btnId + " class='btn btn-dark btn-sm ptp3 pbp3' onclick='AddUOMRow(\"" + tableid + "\",\"" + res.Data[0].PaymentCycleId + "\" )' >Add</a></div>";
                        html += "<table id=" + tableid + " class='table table-bordered table-style text-nowrap mbp0'><thead><tr><th class='text-left' width='50%'>UOM Type</th><th class='text-left' width='30%'>No Of UOM</th><th class='text-center' width='20%'>Action</th></tr></thead><tbody>";
                        for (var j = 0; j < res.Data.length; j++) {
                            html += "<tr><td width='50%' class='UOMType'><select class='form-control UOMddlValue' id=" + ddlid + " name=" + ddlid + " onchange='CheckDuplicateUOMRow(this,\"" + tableid + "\")'><option value=''>--Select UOM --</option>";
                            if (res.Data[j].ListOfUOM.length > 0) {
                                for (var i = 0; i < res.Data[j].ListOfUOM.length; i++) {
                                    if (res.Data[j].ListOfUOM[i].Value == res.Data[j].UnitOfMeasureId.toUpperCase()) {
                                        html += "<option value='" + res.Data[j].ListOfUOM[i].Value + "'  data-type='" + res.Data[j].ListOfUOM[i].UOMType + "' selected>" + res.Data[j].ListOfUOM[i].Text + "</option>";

                                    } else {
                                        html += "<option value='" + res.Data[j].ListOfUOM[i].Value + "'  data-type='" + res.Data[j].ListOfUOM[i].UOMType + "'>" + res.Data[j].ListOfUOM[i].Text + "</option>";
                                    }
                                }
                            }
                            html += "</select></td><td width='30%'><input class='form-control NoOfUOM' oninput='this.value = Math.abs(this.value)' type='number' min='0' value=" + res.Data[j].NoOfUOM + "><input type='hidden' class='PaymentCycleId' value=" + res.Data[j].PaymentCycleId + "><input type='hidden' class='Id' value=" + res.Data[j].Id + "><input type='hidden' class='hdnUniqueId' value=" + res.Data[j].UniqueId + " ></td>";
                            html += "<td width='20%' class='text-center'><a onclick='RemoveUOMRow(this)' class='grid-icon cursor-pointer' title='Delete'><i class='far fa-trash-alt'></i></a></td></tr>";
                        }
                        html += "</tbody></table>";

                        $("#divUOMTables .divbtnAdd").addClass("d-none");

                        if ($("#divUOMTables " + "#" + tableid).length > 0) {
                            $("#divUOMTables " + "#" + divId).removeClass("d-none");
                            $("#divUOMTables " + "#" + tableid).show();
                        }
                        else {
                            $("#divUOMTables").append(html);
                        }
                    }
                    //}
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
        var tableid = $('#PaymentCycleId option:selected').text().trim();
        ShowFinacialSetting(tableid);
    });

    var newPaymentTermOptions = [];

    $(document).on("submit", "#formAddPaymentTerm", function (e) {
        PaymentTermValidation();

        var lastValPc = $("#PaymentTermPopUp #PaymentTermName").val();
        if (parseInt($("#Id").val()) == 0 && newPaymentTermOptions.includes(lastValPc)) {
            toastr.info("Payment Term already exist!", "Validation");
            return false;
        }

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
                    var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#PaymentTermPopUp #PaymentTermName").val() + " </option>";
                    $("#PaymentTermPopUp #PaymentTermName").val('');
                    $("#PaymentTermPopUp").modal('hide');
                    $("#PaymentCycleId").append(optionAddhtml);
                    if (parseInt($("#Id").val()) > 0) {
                        $("#PaymentCycleId").val(res.Data);

                        var ptid = res.Data.toUpperCase();
                        var tableid = "tblUOM-" + ptid;
                        var divId = "div-" + ptid;
                        var btnId = "btnAdd-" + ptid;
                        var html = "";
                        html += "<div class='text-right mb-2 divbtnAdd' id=" + divId + "><a id=" + btnId + " class='btn btn-dark btn-sm ptp3 pbp3' onclick='AddUOMRow(\"" + tableid + "\",\"" + ptid + "\" )' >Add</a></div>";
                        html += "<table id=" + tableid + " class='table table-bordered table-style text-nowrap mbp0'><thead><tr><th class='text-left' width='50%'>UOM Type</th><th class='text-left' width='30%'>No Of UOM</th><th class='text-center' width='20%'>Action</th></tr></thead><tbody>";
                        html += "</tbody></table>";

                        $("#divUOMTables .divbtnAdd").addClass("d-none");

                        $("#divUOMTables .table").hide();

                        $("#divUOMTables").append(html);
                    }
                    else {
                        var lastVal = $('#PaymentCycleId option:last').text().trim();
                        newPaymentTermOptions.push(lastVal);
                        $("#PaymentCycleId option:contains(" + lastVal + ")").attr('selected', 'selected');
                        GenerateFinancialSetting(lastVal.trim());
                    }
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    });

    //$(document).on("click", "#PaymentTermPopUp .close, #PaymentTermPopUp #btnCancel", function (e) {
    //    if ($('#PaymentCycleIdValue').val() == '') {
    //        $('#PaymentCycleId').val('');
    //    }
    //    else {
    //        $('#PaymentCycleId').val($('#PaymentCycleIdValue').val());
    //        ShowFinacialSetting($('#PaymentCycleIdValue').val());
    //    }
    //});

    $("#PaymentTermPopUp").on('hide.bs.modal', function () {
        if ($('#PaymentCycleIdValue').val() == '') {
            $('#PaymentCycleId').val('');
        }
        else {
            $('#PaymentCycleId').val($('#PaymentCycleIdValue').val());
            ShowFinacialSetting($('#PaymentCycleIdValue').val());
        }
    });


    $(document).on("change", "#BillingAddressStateId", function (e) {
        var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#BillingAddressCountyId").empty();
                    $("#BillingAddressCountyId").append("<option value>-- Select --</option>");
                    $("#BillingAddressCityId").empty();
                    $("#BillingAddressCityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#BillingAddressCountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                }
                else {
                    $("#BillingAddressCountyId").empty();
                    $("#BillingAddressCountyId").append("<option value>-- Select --</option>");
                    $("#BillingAddressCityId").empty();
                    $("#BillingAddressCityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("change", "#BillingAddressCountyId", function (e) {
        var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#BillingAddressCityId").empty();
                    $("#BillingAddressCityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#BillingAddressCityId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                }
                else {
                    $("#BillingAddressCityId").empty();
                    $("#BillingAddressCityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("change", "#PhysicalAddressStateId", function (e) {
        var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#PhysicalAddressCountyId").empty();
                    $("#PhysicalAddressCountyId").append("<option value>-- Select --</option>");
                    $("#PhysicalAddressCityId").empty();
                    $("#PhysicalAddressCityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#PhysicalAddressCountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $("#PhysicalAddressCountyId").empty();
                    $("#PhysicalAddressCountyId").append("<option value>-- Select --</option>");
                    $("#PhysicalAddressCityId").empty();
                    $("#PhysicalAddressCityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("change", "#PhysicalAddressCountyId", function (e) {
        var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
        $.ajax({
            url: _url,
            type: "Get",
            dataType: "json",
            traditional: true,
            contentType: "application/json; charset=utf-8",
            success: function (response, Status, xhr) {
                if (response.Code == 200 && response.Data != undefined) {
                    $("#PhysicalAddressCityId").empty();
                    $("#PhysicalAddressCityId").append("<option value>-- Select --</option>");
                    if (response.Data.length > 0) {
                        for (var i = 0; i < response.Data.length; i++) {
                            $("#PhysicalAddressCityId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                        }
                        /*$("#ItemClassId").val(response.Data[0].Value);*/
                    }
                } else {
                    $("#PhysicalAddressCityId").empty();
                    $("#PhysicalAddressCityId").append("<option value>-- Select --</option>");
                }
            },
            error: function () {
                //NotifyMsg("An error has occured!!!", "danger");
            }
        });

    });

    $(document).on("submit", "#formVendor", function (e) {
        var selectedValPt = $('#PaymentCycleId option:selected').text();
        $("#PaymentTermSelectedOption").val(selectedValPt);
        var newPaymentTerms = newPaymentTermOptions.join("|");
        $("#NewPaymentTerms").val(newPaymentTerms);
        if ($("#IsAccessVendorPannel").is(":checked") == true) {
            if ($('#VendorEmail').val() == "" || $('#VendorEmail').val() == undefined) {
                toastr.info("Please Enter Vendor Email.", "Validation");
                return false;
            }
        }

        VendorValidation();
        e.preventDefault();
        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }
                else {
                    //var i = 0;
                    //$("#tblvendorItemUOMDetail tbody tr").each(function () {
                    //    var td = $(this);
                    //    var vendorId = td.find(".hdnVendorId").html();
                    //    if (parseInt(vendorId) == 0) {
                    //        var itemCodeId = td.find(".hdnItemCodeId").text();
                    //        var uomId = td.find(".hdnUOMId").text();
                    //        var price = td.find(".hdnPrice").text();
                    //        arr.push({ name: "NewVendorItemDetailsViewModels[" + i + "].VendorId", value: vendorId, type: "nvarchar" });
                    //        arr.push({ name: "NewVendorItemDetailsViewModels[" + i + "].ItemCodeId", value: itemCodeId, type: "Guid" });
                    //        arr.push({ name: "NewVendorItemDetailsViewModels[" + i + "].UOMId", value: uomId, type: "Guid" });
                    //        arr.push({ name: "NewVendorItemDetailsViewModels[" + i + "].Price", value: price, type: "decimal(18,2)" });
                    //    }
                    //    i++;
                    //});
                    var j = 0;
                    $("#tblItemTaxDetail tbody tr").each(function () {
                        var td = $(this);
                        var vendorId = td.find(".hdnVendorIdtx").html();
                        if (parseInt(vendorId) == 0) {
                            var itemCodeId = td.find(".hdnItemCodeIdtx").text();
                            var taxId = td.find(".hdnTaxIdtx").text();
                            var txPercent = td.find(".txPercent").text();
                            arr.push({ name: "VendorItemTaxDetailsViewModels[" + j + "].VendorId", value: vendorId, type: "nvarchar" });
                            arr.push({ name: "VendorItemTaxDetailsViewModels[" + j + "].ItemCodeId", value: itemCodeId, type: "Guid" });
                            arr.push({ name: "VendorItemTaxDetailsViewModels[" + j + "].TaxId", value: taxId, type: "Guid" });
                            arr.push({ name: "VendorItemTaxDetailsViewModels[" + j + "].TaxPercentage", value: txPercent, type: "decimal(18,2)" });
                        }
                        j++;
                    });


                    var k = 0;
                    $("#divUOMTables .table").each(function () {
                        var tableId = $(this).attr("id");
                        $("#" + tableId + " tbody tr").each(function () {
                            var td = $(this);
                            //var uomtype = td.find(".UOMType").text();
                            var pkid = td.find(".Id").val();
                            var ptid = td.find(".PaymentCycleId").val();
                            var uomddlvalue = td.find(".UOMddlValue").val();
                            var noOfUOM = td.find(".NoOfUOM").val();
                            arr.push({ name: "VendorFinancialSettingViewModel[" + k + "].Id", value: pkid, type: "Guid" });
                            arr.push({ name: "VendorFinancialSettingViewModel[" + k + "].PaymentCycleId", value: ptid, type: "nvarchar" });
                            //arr.push({ name: "VendorFinancialSettingViewModel[" + k + "].UOMType", value: uomtype, type: "nvarchar" });
                            arr.push({ name: "VendorFinancialSettingViewModel[" + k + "].UnitOfMeasureId", value: uomddlvalue, type: "Guid" });
                            arr.push({ name: "VendorFinancialSettingViewModel[" + k + "].NoOfUOM", value: noOfUOM, type: "int" });
                            k++;
                        });

                    });

                    var l = 0;
                    deleteUomArray.forEach(function (deletedUOM) {
                        arr.push({ name: "DeletedVendorFinancialSettings[" + l + "].Id", value: deletedUOM.Id, type: "Guid" });
                        arr.push({ name: "DeletedVendorFinancialSettings[" + l + "].PaymentCycleId", value: deletedUOM.PaymentCycleId, type: "nvarchar" });
                        arr.push({ name: "DeletedVendorFinancialSettings[" + l + "].UnitOfMeasureId", value: deletedUOM.UnitOfMeasureId, type: "Guid" });
                        arr.push({ name: "DeletedVendorFinancialSettings[" + l + "].NoOfUOM", value: deletedUOM.NoOfUOM, type: "int" });
                        l++;
                    });

                    return true;
                }
            },
            success: function (res) {
                if (res.Code == 200) {
                    window.location.href = "/ManageVendor/Index";
                    toastr.success(res.Message, "Success");
                }
                else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            Errors: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;

    });

    $(document).on("click", "#btnAddVendorContact", function () {
        var _url = '/ManageVendor/AddVendorContact';
        $.ajax({
            url: _url,
            type: 'GET',
            success: function (result) {
                $('#tblVendorContacts tbody').append(result)
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });

    });

    $(document).on("click", "#btnExportVendorContacts", function () {
        var Id = $('#Id').val();
        var _url = '/ManageVendor/ExportVendorContacts?Id=' + Id;
        window.location.href = _url;
    });

    $("#VendorId").change(function () {
        SearchVendor();
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#mvcolumname", function (e) {
        var grid = $("#VendorListGrid").data("kendoGrid");
        var ColumnName = $("#mvcolumname").val();
        if (findValueInArray("Date Added", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("City", ColumnName)) {
            grid.showColumn("PhysicalAddressCity");
        }
        else {
            grid.hideColumn("PhysicalAddressCity");
        }
        if (findValueInArray("Last Updated By", ColumnName)) {
            grid.showColumn("LastUpdatedByName");
        }
        else {
            grid.hideColumn("LastUpdatedByName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Payment Cycle Name", ColumnName)) {
            grid.showColumn("PaymentCycleName");
        }
        else {
            grid.hideColumn("PaymentCycleName");
        }
        if (findValueInArray("State", ColumnName)) {
            grid.showColumn("PhysicalAddressState");
        }
        else {
            grid.hideColumn("PhysicalAddressState");
        }
        if (findValueInArray("Term", ColumnName)) {
            grid.showColumn("PaymentTermNote");
        }
        else {
            grid.hideColumn("PaymentTermNote");
        }
        if (findValueInArray("Vendor ID", ColumnName)) {
            grid.showColumn("VendorId");
        }
        else {
            grid.hideColumn("VendorId");
        }
        if (findValueInArray("Vendor Name", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Vendor Class / Vendor Type", ColumnName)) {
            grid.showColumn("ItemClassName");
        }
        else {
            grid.hideColumn("ItemClassName");
        }
    });

    ManageVendergridLoadHideColumn('ManageVender', 'VendorListGrid');
    ManageVendergridLoadHideColumn('VendorRatesGrid', 'VendorItemUOMGrid');
    ManageVendergridLoadHideColumn('VendorBillsGrid', 'VendorPOInvoicesListGrid');


    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#VendorListGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

}); //end document ready()

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#VendorListGrid").data("kendoGrid");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var approvedStatus = $(this).attr("data-approvedstatus"); // Get the approved status attribute

        if (approvedStatus == "1") { // Check if approved status is 1
            var dataItem = grid.dataItem(row);
            idSArr.push(dataItem.id);
        }
    });


    //grid.tbody.find("input:checked").closest("tr").each(function (index) {
    //    var row = $(this);
    //    var grid = row.closest(".k-grid").data("kendoGrid");
    //    var dataItem = grid.dataItem(row);
    //    idSArr.push(dataItem.id);
    //});

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/ManageVendor/VendorApproveReject',
                    data: { vidS: idSArr, status: status },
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
        toastr.info("Please select at least one vendor whose status is pending", "Validation");
    }
}

function AllDelete() {
    var idSArr = [];
    debugger;
    var grid = $("#VendorListGrid").data("kendoGrid");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });
    
    if (idSArr.length > 0) {

        var statusText = "";
   
            if (!confirm('Are you sure, you want to Delete ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/ManageVendor/AllDelete',
                    data: { vidS: idSArr, status: status },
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
                            toastr.error(res.Message, "Error");
                            CommonGridRefresh();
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
        toastr.info("Please select at least one vendor", "Validation");
    }
}

$(document).on("change", ".ddlVCState", function (e) {
    var currentrow = $(this).closest('.data-item');
    var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                currentrow.find(".ddlVCCounty").empty();
                currentrow.find(".ddlVCCounty").append("<option value>-- Select --</option>");
                currentrow.find(".ddlVCCity").empty();
                currentrow.find(".ddlVCCity").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        currentrow.find(".ddlVCCounty").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                currentrow.find(".ddlVCCounty").empty();
                currentrow.find(".ddlVCCounty").append("<option value>-- Select --</option>");
                currentrow.find(".ddlVCCity").empty();
                currentrow.find(".ddlVCCity").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", ".ddlVCCounty", function (e) {
    var currentrow = $(this).closest('.data-item');
    var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                currentrow.find(".ddlVCCity").empty();
                currentrow.find(".ddlVCCity").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        currentrow.find(".ddlVCCity").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                currentrow.find(".ddlVCCity").empty();
                currentrow.find(".ddlVCCity").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$("#mvcolumname").selectpicker({
    liveSearch: true
});

$("#columnVendorRates").selectpicker({
    liveSearch: true
});

$("#ColumnVendorBillsGrid").selectpicker({
    liveSearch: true
});

function DeleteVendorTaxRate(that, id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ManageVendor/DeleteVendorTaxRate?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $(that).closest('tr').remove();
                } else {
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

//function findValueInArray(value, arr) {
//    for (var i = 0; i < arr.length; i++) {
//        var name = arr[i];
//        if (name == value) {
//            return true;
//        }
//    }
//    return false;
//}

function ManageVendergridSaveColumn() {
    var grid = $("#VendorListGrid").data("kendoGrid");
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

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'Id') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'Id') {
    //            arr.push(data);
    //        }
    //    }
    //}
    if (arr.length > 0) {
        var _url = '/ManageVendor/SaveGridColumnDynamic';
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

$(document).on("click", "#vendorPriceSheet", function (e) {
    SetTimeOut("VendorItemUOMGrid");
});
$(document).on("click", "#bills", function (e) {
    SetTimeOut("VendorPOInvoicesListGrid");
});

function SetTimeOut(gridName) {
    setTimeout(function () {
        kendo.resize($("#" + gridName));
    }, 200)
}

function ManageVendergridLoadHideColumn(gridName, kendoGridName) {
    var _url = '/ManageVendor/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        data: { gridName: gridName },
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    //var grid = $("#VendorListGrid").data("kendoGrid");
                    var grid = $('#' + kendoGridName).data("kendoGrid");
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
                //var grid = $("#VendorListGrid").data("kendoGrid");
                var grid = $('#' + kendoGridName).data("kendoGrid");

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


function showVendorClass(data) {
    var ItemClassName = "";
    if (data != null && data != undefined) {
        if (data.ItemClassName != null && data.ItemClassName.length > 1)
            if (data.ItemClassName.length > 50)
                ItemClassName = data.ItemClassName.substring(0, 50) + ' <a href="javascript: void (0)" onClick="ViewVendorClass(`' + data.ItemClassName + '`,`' + data.VendorName + '`)">...more</a>';
            else
                ItemClassName = data.ItemClassName;
    }
    return ItemClassName;
}

function ViewVendorClass(ItemClassName, VendorName) {
    $("#ViewNote").modal('show');
    $("#ViewNote .modal-title .modal-title").text(VendorName + " - Vendor Class / Vendor Type");
    $("#ViewNote .modal-body #txtFullNote").val(ItemClassName);
}

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    var VendorId = document.getElementById('VendorId').value;
    return {
        SearchText: SearchText,
        VendorId: VendorId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportPOInvoices() {
    var SearchText = document.getElementById('SearchTextPOInvoices').value;
    var VendorId = document.getElementById('Id').value;
    return {
        SearchText: SearchText,
        VendorId: VendorId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function deleteVendorRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/ManageVendor/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#VendorListGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function StatusFilterList(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/ManageVendor/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ClearSearch() {
    $("#SearchText").val('');
    $("#VendorId").val('');
    ClearAllFilters("VendorListGrid");
}

function ClearPOInvoicesSearch() {
    $("#SearchTextPOInvoices").val('');
    ClearAllFilters("VendorPOInvoicesListGrid");
}


function SearchVendor() {
    $("#VendorListGrid").data("kendoGrid").dataSource.page(1);
}

function SearchPOInvoices() {
    $("#VendorPOInvoicesListGrid").data("kendoGrid").dataSource.page(1);
}


$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchVendor();
    }
});

$("#SearchTextPOInvoices").keypress(function (event) {
    if (event.which == 13) {
        SearchPOInvoices();
    }
});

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

function RemoveRow(that) {
    $(that).closest('tr').remove();
};

function VendorValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formVendor").validate({
        ignore: "",
        rules: {
            VendorID: { required: true, maxlength: 100 },
            VendorName: { required: true, maxlength: 100 },
            Status: { required: true },
            Email: { email: true, maxlength: 100 },
            VendorEmail: { email: true, maxlength: 100 },
            Web: { maxlength: 100 },
            Phone1: { maxlength: 10, regex: "^[0-9]{10}$" },
            Phone2: { maxlength: 10, regex: "^[0-9]{10}$" },
            Fax: { maxlength: 50 },
            AccountReference: { maxlength: 50 },
            BillingAddressZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
            PhysicalAddressZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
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

    jQuery.validator.addClassRules("txtVCCompanyName", {
        maxlength: 150
    });
    jQuery.validator.addClassRules("txtVCName", {
        required: true,
        maxlength: 200
    });
    jQuery.validator.addClassRules("txtVCPhone", {
        required: true,
        maxlength: 20
    });
    jQuery.validator.addClassRules("Pass", {
        required: true,
        maxlength: 150
    });

    jQuery.validator.addClassRules("txtVCEmail", {
        email: true,
        maxlength: 100
    });

    jQuery.validator.addClassRules("txtVCJobTitle", {
        maxlength: 200
    });
    jQuery.validator.addClassRules("ddlVCNotification", {
        maxlength: 5
    });
}

function VendorApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }

    var statuscode = 2;
    var _url = '/ManageVendor/VendorApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { vidS: Id, status: statuscode },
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
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function VendorReject(Id) {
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
    var statuscode = 3;
    var _url = '/ManageVendor/VendorApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { vidS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#VendorListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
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
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }
    var statuscode = 3;
    var _url = '/ManageVendor/VendorApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { vidS: IdS, status: status, reason: txtReason },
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

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#VendorListGrid').data('kendoGrid').dataSource.read();
}

function SearchContact() {
    var value = $("#SearchTextContact").val().toLowerCase();
    $("#tblVendorContacts tr").filter(function () {
        $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
    });
}

$("#SearchTextContact").keypress(function (event) {
    if (event.which == 13) {
        event.preventDefault();
        SearchContact();
    }

});

function ClearContactSearch() {
    $("#SearchTextContact").val('');
    SearchContact();
}

function ShowImagePreview(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            /*$('#fileName').val(input.files[0].name);*/
            $(input).closest('tr').find(".fileName").val(input.files[0].name);
        };
        reader.readAsDataURL(input.files[0]);
    }
}

function GetDetails(VendorId, ItemCodeId, ItemName) {
    var _url = '/ManageVendor/GetVendorUnitList';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { vendorId: VendorId, itemCodeId: ItemCodeId, itemName: ItemName },
        success: function (result) {
            $("#ItemDetail").modal('show');
            $("#ItemDetail .modal-title").html("Item Unit Details");
            $("#ItemDetail .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function GetTaxDetails(VendorId, ItemCodeId, ItemName) {
    var _url = '/ManageVendor/GetVendorItemTaxesList';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { vendorId: VendorId, itemCodeId: ItemCodeId, itemName: ItemName },
        success: function (result) {
            $("#ItemDetail").modal('show');
            $("#ItemDetail .modal-title").html("Item Tax Details");
            $("#ItemDetail .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function PaymentTermValidation() {
    $("#formAddPaymentTerm").validate({
        rules: {
            PaymentTermName: { required: true, maxlength: 200 }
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


function VendorUOMPriceValidation() {
    $("#formVendorPriceCost").validate({
        rules: {
            ItemCodeId: { required: true },
            UOMforCustomerAndVendorId: { required: true },
            Price: { required: true }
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


function VendorTaxValidation() {
    $("#formItemTax").validate({
        rules: {
            ItemCodeId: { required: true },
            TaxId: { required: true },
            TaxPercentage: { required: true }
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


//function EditPriceCost(that) {
//    index = $(that).closest('tr').index();
//    var uniqueId = $(that).closest("tr").find(".hdnUniqueId").text()
//    var object = {
//        PriceCostInfoId: $(that).closest("tr").find(".hdnPriceCostInfoId").text(),
//        VendorId: $(that).closest("tr").find(".hdnVendorId").text(),
//        ItemCodeId: $(that).closest("tr").find(".hdnItemCodeId").text(),
//        UOMforCustomerAndVendorId: $(that).closest("tr").find(".hdnUOMId").text(),
//        Price: $(that).closest("tr").find(".hdnPrice").text(),
//        ItemCodeName: $(that).closest("tr").find(".ItemCodeName").text(),
//        ItemDescription: $(that).closest("tr").find(".ItemDescription").text(),
//        ItemCategoryName: $(that).closest("tr").find(".ItemCategoryName").text(),
//        ItemClassName: $(that).closest("tr").find(".ItemClassName").text(),
//        UnitOfMeasureName: $(that).closest("tr").find(".UnitOfMeasureName").text(),
//        UniqueId: $(that).closest("tr").find(".hdnUniqueId").text()
//    }
//    var _url = '/ManageVender/EditPriceCost';
//    $.ajax({
//        url: _url,
//        type: 'POST',
//        data: { model: object },
//        success: function (result) {
//            $("#AddUOMPopUp").modal('show');
//            $("#AddUOMPopUp #UniqueId").val(uniqueId);
//            $("#AddUOMPopUp .modal-title").html("Edit Price Cost");
//            $("#AddUOMPopUp .modal-body").html(result);
//        },
//        error: function (jqXHR) {
//        },
//        complete: function (jqXHR, status) {
//        }
//    });
//}

function EditVendorTaxRate(that) {
    indexes = $(that).closest('tr').index();
    var uniqueId = $(that).closest("tr").find(".hdnUniqueIdtx").text()
    var object = {
        Id: $(that).closest("tr").find(".hdnIdtx").text(),
        VendorId: $(that).closest("tr").find(".hdnVendorIdtx").text(),
        ItemName: $(that).closest("tr").find(".ItemNametx").text(),
        ItemCodeId: $(that).closest("tr").find(".hdnItemCodeIdtx").text(),
        TaxId: $(that).closest("tr").find(".hdnTaxIdtx").text(),
        TaxName: $(that).closest("tr").find(".TaxNametx").text(),
        TaxPercentage: $(that).closest("tr").find(".txPercent").text(),
        UniqueId: $(that).closest("tr").find(".hdnUniqueIdtx").text()
    }
    var _url = '/ManageVendor/EditVendorTaxRate';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { model: object },
        success: function (result) {
            $("#AddItemTaxPopUp").modal('show');
            $("#AddItemTaxPopUp #UniqueId").val(uniqueId);
            $("#AddItemTaxPopUp .modal-title").html("Edit Item Tax");
            $("#AddItemTaxPopUp .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function EditItemTax(id) {
    window.location.href = "/ManageVendor/edit/" + id + "?isListlocation=No#parentHorizontalTab3";

}

function EditItemUOM(id) {
    //window.location.href = "/managevender/edit/" + id + "?isListlocation=No#parentHorizontalTab3";
    //window.location.href = "/ManageVender/VendorItemDetails?vendorId=" + id;
    window.location.href = "/ManageVendor/edit/" + id + "?isListlocation=No#parentHorizontalTab4";
}

function VendorNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/VendorNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorIDFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/VendorIDFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorClassTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/VendorClassTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function UpdateByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/UpdateByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function CityFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/CityFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function StateFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/StateFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function PaymentCycleFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/PaymentCycleFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function GenerateFinancialSetting(ptId) {
    var divId = "div-" + ptId;
    var tableid = "tblUOM-" + ptId;
    var btnId = "btnAdd-" + ptId;
    var html = "";
    html += "<div class='text-right mb-2 divbtnAdd' id=" + divId + "><a id=" + btnId + " class='btn btn-dark btn-sm ptp3 pbp3' onclick='AddUOMRow(\"" + tableid + "\",\"" + ptId + "\" )' >Add</a></div>";
    html += "<table id=" + tableid + " class='table table-bordered table-style text-nowrap mbp0'><thead><tr><th class='text-left' width='50%'>UOM Type</th><th class='text-left' width='30%'>No Of UOM</th><th class='text-center' width='20%'>Action</th></tr></thead>";
    //html += "<tbody><tr><td width='50%' class='UOMType'>Daily</td><td width='50%'><input class='form-control NoOfUOM' type='number' value='0'><input type='hidden' class='PaymentCycleId' value=" + ptId + "><input type='hidden' class='Id'></td></tr><tr><td width='50%' class='UOMType'>Weekly</td><td width='50%'><input class='form-control NoOfUOM' type='number' value='0'><input type='hidden' class='PaymentCycleId' value=" + ptId + "><input type='hidden' class='Id'></td></tr><tr><td width='50%' class='UOMType'>Monthly</td><td width='50%'><input class='form-control NoOfUOM' type='number' value='0'><input type='hidden' class='PaymentCycleId' value=" + ptId + "><input type='hidden' class='Id'></td></tr></tbody></table>";
    //html += "<tbody><tr><td></td><td></td></tr></tbody></table>";
    html += "<tbody></tbody></table>";

    $("#divUOMTables .divbtnAdd").hide();
    $("#divUOMTables" + divId).show();

    $("#divUOMTables .table").hide();
    $("#divUOMTables").append(html);
}

function ShowFinacialSetting(id) {
    $("#divUOMTables .table").hide();
    $("#divUOMTables .divbtnAdd").addClass("d-none");
    $("#divUOMTables " + "#div-" + id).removeClass("d-none");
    $("#divUOMTables #tblUOM-" + id).show();
}

//var UOMddlId = 1;
function AddUOMRow(tblId, ptId) {
    var _url = '/ManageVendor/AddUOMSetting';
    var vendorId = $('#Id').val();
    $.ajax({
        url: _url,
        type: 'GET',
        data: { vendorId: vendorId },
        success: function (res) {
            if (res != undefined && res.Code == 200 && res.Data != undefined) {
                var UOMddlId = $("#" + tblId + " tbody tr").length;
                var ddlid = "ddlUOM-" + ptId + "-" + parseInt(UOMddlId + 1);
                var uniqueId = "id" + Math.random().toString(16).slice(2);
                var trHtml = "<tr><td width='50%' class='UOMType'><select class='form-control UOMddlValue' id=" + ddlid + " name=" + ddlid + " onchange='CheckDuplicateUOMRow(this,\"" + tblId + "\")'><option value=''>--Select UOM --</option></select></td>";
                trHtml += "<td width='30%'><input class='form-control NoOfUOM' type='number' min='0' oninput='this.value = Math.abs(this.value)' value='0'><input type='hidden' class='PaymentCycleId' value=" + ptId + "><input type='hidden' class='Id'><input type='hidden' class='hdnUniqueId' value=" + uniqueId + " ></td>";
                trHtml += "<td width='20%' class='text-center'><a onclick='RemoveUOMRow(this)' class='grid-icon cursor-pointer' title='Delete'><i class='far fa-trash-alt'></i></a></td></tr>";
                $("#divUOMTables  #" + tblId + " tbody").append(trHtml);
                //UOMddlId++;
                if (res.Data.length > 0) {
                    for (var i = 0; i < res.Data.length; i++) {
                        $("#" + ddlid).append("<option value='" + res.Data[i].Value + "'  data-type='" + res.Data[i].UOMType + "'>" + res.Data[i].Text + "</option>");
                    }
                }
            }
            else {
                toastr.error(res.Message, 'Error');
            }
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}


function RemoveUOMRow(that) {
    $(that).closest('tr').remove();

    if ($('#Id').val() > 0) {
        var pkid = $(that).closest('tr').find(".Id").val();
        var ptid = $(that).closest('tr').find(".PaymentCycleId").val();
        var uomddlvalue = $(that).closest('tr').find(".UOMddlValue").val();
        var noOfUOM = $(that).closest('tr').find(".NoOfUOM").val();

        var object = {};
        object['Id'] = pkid;
        object['PaymentCycleId'] = ptid;
        object['UnitOfMeasureId'] = uomddlvalue;
        object['NoOfUOM'] = noOfUOM;
        deleteUomArray.push(object);
    }
}

function CheckDuplicateUOMRow(that, tblid) {
    var uomvalue = $(that).val();
    var uniqueId = $(that).closest('tr').find('.hdnUniqueId').val();
    var IsDupRec = false;
    $("#" + tblid + " > tbody > tr").each(function () {
        var uomidval = $(this).find(".UOMddlValue").val();
        var uniqueIdGrid = $(this).find(".hdnUniqueId").val();
        if (uomvalue == uomidval && uniqueIdGrid != uniqueId) {
            toastr.info('This UOM record already exists!', 'Validation');
            $(that).val('');
            IsDupRec = true;
        }
    });
    if (IsDupRec)
        return false;
}

function PrivewFileVendorInvoice(file, id, invoiceNo, invoiceApprovedStatus) {
    var _url = '/ManageVendor/GetPOInvoiceComment';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id },
        success: function (result) {
            var statusHtml = "";
            if (parseInt(invoiceApprovedStatus) == 1) {
                statusHtml = "<span class='badge badge-warning'>Pending</span>";
            }
            else if (parseInt(invoiceApprovedStatus) == 2) {
                statusHtml = "<span class='badge badge-success'>Approved</span>";
            }
            else if (parseInt(invoiceApprovedStatus) == 3) {
                statusHtml = "<span class='badge badge-danger'>On Hold / Rejected</span>";
            }
            $("#divInvApprovedStatus").html(statusHtml);
            $("#poinvoiceno").html("<b>Invoice # :</b> " + invoiceNo);
            $(".card-footer #InvoiceId").val(id);
            $(".msg_card_body").html('');
            $(".msg_card_body").html(result);

            var documentType = 'type="application/pdf"';
            var isSafari = /^((?!chrome|android).)*safari/i.test(navigator.userAgent);

            if (isSafari) {
                documentType = '';
            }

            var html = '<div class="col-md-12">' +
                '<div class="col-12" >' +
                '<div class="row gutter-20">' +
                '<embed id="embedJobsheet" src="" ' + documentType + ' frameBorder="0" scrolling="auto" style="height:750px;width:100%;"/>' +
                '</div></div></div>'
            if (file != undefined && file != '') {
                $("#documentViewer").html('');
                $("#documentViewer").html(html);
                $("#documentViewer embed").attr('src', '');
                $("#documentViewer embed").attr('src', file + "#navpanes=0");
            }
            $(".divDocumentViewer").removeClass("d-none");
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function CloseVendorInvoicePrivewFiles() {
    $(".divDocumentViewer").addClass("d-none");
}


function PrivewFileInvoice(file, id, poid) {
    // Invoices Sections load
    //$("#BilledOutDetailTabs").html('');

    var documentType = 'type="application/pdf"';
    var isSafari = /^((?!chrome|android).)*safari/i.test(navigator.userAgent);

    if (isSafari) {
        documentType = '';
    }

    var html = '<div class="col-md-12">' +
        '<div class="col-12" >' +
        '<div class="row gutter-20">' +
        '<iframe id="embedJobsheet" src="" ' + documentType + ' frameBorder="0" scrolling="auto" style="height:750px;width:100%;"/>' +
        '</div></div></div>'
    if (file != undefined && file != '') {
        $("#documentViewer").html('');
        $("#documentViewer").html(html);
        $("#documentViewer iframe").attr('src', '');
        $("#documentViewer iframe").attr('src', file + "#navpanes=0");
    }
    $(".divDocumentViewer").removeClass("d-none");

}

function GetTerms(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetTerms"
            }
        },
        optionLabel: "--Select--"
    });
}


function gridVendorItemUOMSaveColumn() {
    var grid = $("#VendorItemUOMGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            console.log(obj.field);
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            console.log(obj.field);
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/ManageVendor/SaveVendorItemUOMGridColumn';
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

function gridVendorBillsSaveColumn() {
    var grid = $("#VendorPOInvoicesListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if ($(this).hasClass('selected')) {
            console.log(obj.field);
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = true;
            data.SortOrder = i;
            arr.push(data);
        } else {
            console.log(obj.field);
            data.ColumnName = obj.field;
            data.DisplayName = $(this).find('span').text();
            data.IsVisible = false;
            data.SortOrder = i;
            arr.push(data);
        }
    });

    if (arr.length > 0) {
        var _url = '/ManageVendor/SaveVendorBillsGridColumn';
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

//Vendor Item Rates Grid Filter
function VendorItemsItemCodeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var vendorId = $('#Id').val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorItemsItemCodeFilter?vendorId=" + vendorId
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorItemsItemDescriptionFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var vendorId = $('#Id').val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorItemsItemDescriptionFilter?vendorId=" + vendorId
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorItemsItemCategoryFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var vendorId = $('#Id').val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorItemsItemCategoryFilter?vendorId=" + vendorId
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorItemsItemClassFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var vendorId = $('#Id').val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorItemsItemClassFilter?vendorId=" + vendorId
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorItemsUOMFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var vendorId = $('#Id').val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorItemsUOMFilter?vendorId=" + vendorId
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorBillsPONoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var vendorId = $('#Id').val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorBillsPONumberFilter?vendorId=" + vendorId
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorBillsBillNoFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var vendorId = $('#Id').val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorBillsBillNoFilter?vendorId=" + vendorId
            }
        },
        optionLabel: "--Select--"
    });
}

function VendorBillsPaymentMethodFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    var vendorId = $('#Id').val();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorBillsPaymentMethodFilter?vendorId=" + vendorId
            }
        },
        optionLabel: "--Select--"
    });
}


function VendorBillsStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/ManageVendor/GetVendorBillsStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


////function ExportVendor() {
////    var grid = $("#VendorListGrid").data("kendoGrid");

////    //Unhide all hidden columns before export
////    grid.columns.forEach(function (column, index) {
////        if (column.hidden) {
////            grid.showColumn(index);
////        }
////    });

////    grid.saveAsExcel();

////    ManageVendergridLoadHideColumn('ManageVender', 'VendorListGrid');
////}

////function ExportVendorListHeader(e) {

////    var sheet = e.workbook.sheets[0];


////    // List of column names to skip in the export
////    var columnsToSkip = ["ApprovedStatus", "Id"];

////    // Ensure hidden columns are included in the export
////    var grid = $("#VendorListGrid").data("kendoGrid");
////    var visibleColumns = grid.columns;

////    for (var i = sheet.columns.length - 1; i >= 0; i--) {
////        var column = visibleColumns[i];

////        // If the column field or title is in the columnsToSkip list, remove it
////        if (columnsToSkip.includes(column.field) || columnsToSkip.includes(column.title)) {
////            // Remove the column from the export
////            for (var rowIndex = 0; rowIndex < sheet.rows.length; rowIndex++) {
////                var row = sheet.rows[rowIndex];
////                row.cells.splice(i, 1); // Remove the cell from each row
////            }

////            // Now remove the column itself
////            sheet.columns.splice(i, 1); // Remove the column itself

////        }
////    }

////    // Adjust date format for any date fields
////    for (var rowIndex = 1; rowIndex < sheet.rows.length; rowIndex++) {
////        var row = sheet.rows[rowIndex];
////        for (var cellIndex = 0; cellIndex < row.cells.length; cellIndex++) {
////            if (row.cells[cellIndex].value instanceof Date) {
////                var date = new Date(row.cells[cellIndex].value);
////                var options = {
////                    year: 'numeric',
////                    month: '2-digit',
////                    day: '2-digit'
////                };
////                var dateExcel = date.toLocaleString('en-US', options);
////                dateExcel = dateExcel.replace(',', ''); // Remove the comma from the formatted date
////                row.cells[cellIndex].value = dateExcel;
////            }
////        }
////    }

////    // Set auto width for all columns
////    for (var i = 0; i < sheet.columns.length; i++) {
////        sheet.columns[i].autoWidth = true;
////    }
////}


$('#btnImportVendor').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/ManageVendor/UploadExcel";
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
                        '<th style="width:150px">Vendor Name</th>' +
                        '<th style="width:150px">Company Name</th>' +
                        '<th style="width:150px">Contact Name</th>' +
                        '<th style="width:150px">Email</th>' +
                        '<th style="width:150px">Phone1</th>' +
                        '<th style="width:150px">Billing Address</th>' +
                        '<th style="width:150px">Status</th>' +
                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<td>' + res.Data[i].VendorName + '</td>';
                        html += '<td>' + res.Data[i].CompanyName + '</td>';
                        html += '<td>' + res.Data[i].ContactName + '</td>';
                        html += '<td>' + res.Data[i].ContactEmail + '</td>';
                        html += '<td>' + res.Data[i].ContactPhone1 + '</td>';
                        html += '<td>' + res.Data[i].BillingAddress + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#VendorTbl .modal-body").html(html);
                    $("#VendorTbl").modal('show');
                }

                $("#VendorListGrid").data("kendoGrid").dataSource.read();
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

function ExportVendorAllPages() {
    var request = GetGridDataSourceRequest("VendorListGrid");
    var dataSource = $("#VendorListGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ManageVendor/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}


