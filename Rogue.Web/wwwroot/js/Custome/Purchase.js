let fileQueue = [];
var isResizing = false;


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




$("#columnamePOList").selectpicker({
    liveSearch: true
});

$("#columnamePOOpenList").selectpicker({
    liveSearch: true
});

$("#columnamePOReadyToBatchList").selectpicker({
    liveSearch: true
});


$("#columnamePOClosedList").selectpicker({
    liveSearch: true
});

$("#CloumnPOArchivedList").selectpicker({
    liveSearch: true
});

function RecieptInInvoiceAssign() {
    var checkboxes = $('.IsAssignInvoice');
    if ($(".assignInvoice").val() == '') {
        toastr.info("Please select bill.", "Info");
        return;
    }
    if (checkboxes.is(':checked') == false) {
        toastr.info("Please At least one receipt.", "Info");
        return;
    }
    var arr = new Array();
    var InvoiceId = $(".assignInvoice").val();
    $('#tblRecieptDetail tbody tr').each(function (a, that) {
        //if ($(that).closest('tr').find('.IsAssignInvoice').is(':checked')) {
        //    var recieptId = $(that).closest('tr').find('.RecieptId').val();
        //    var data = {};
        //    data.ReceiptId = recieptId;
        //    data.InvoiceId = InvoiceId;
        //    arr.push(data);
        //}

        //$('input[name="name_of_your_radiobutton"]:checked').val();

        if ($(that).closest('tr').find('input[name="IsAssignInvoice"]').is(":checked")) {
            var recieptId = $(that).closest('tr').find('.RecieptId').val();
            var data = {};
            data.ReceiptId = recieptId;
            data.InvoiceId = InvoiceId;
            arr.push(data);
        }
    });


    var _url = '/PurchaseOrder/SaveAssignReceiptInvoice';
    $.ajax({
        url: _url,
        type: "POST",
        data: { ReceiptList: arr },
        success: function (response, Status, xhr) {
            if (response.Code == 200) {
                toastr.success(response.Message, "Success");
                /* window.location.href = "/PurchaseOrder/Index?isListlocation=No#parentHorizontalTab2";*/
                ReciptReload($("#PurchaseOrderId").val())
            } else {
                toastr.error("Internal Server Error", "Error");
            }
        },
        error: function () {
            toastr.error("Internal Server Error", "Error");
        }
    });

}


function findValueInArray(value, arr) {
    for (var i = 0; i < arr.length; i++) {
        var name = arr[i];
        if (name == value) {
            return true;
        }
    }
    return false;
}


function showHideRowPOHistory(row) {
    if ($("#" + row).is(':visible')) {
        $("#" + row).toggle();
    } else {
        var _url = '/PurchaseOrder/ViewHistoryDetail';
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

function RedirectPOInvoiceTab(purchaseOrdderId) {
    window.location.href = '/Purchaseorder/Edit?purchaseOrderId=' + purchaseOrdderId + '&isListlocation=No#parentHorizontalTab2';
}

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportPOOpenList() {
    var SearchText = document.getElementById('SerchTextPOOpenList').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportBatchPOList() {
    var SearchText = document.getElementById('SerchTextBatchPOList').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportCloseList() {
    var SearchText = document.getElementById('SerchTextCloseList').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function GetItemDetail(Id, PoNo, PoName) {
    var _url = '/PurchaseOrder/GetItemDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, poNo: PoNo, PoName: PoName },
        success: function (result) {
            $("#ItemDetail").modal('show');
            $("#ItemDetail .modal-title").html("Item Detail");
            $("#ItemDetail .modal-body").html(result);

            $('.datetimepickerReceivedDate').datetimepicker({
                useCurrent: false,
                format: 'MM/DD/YYYY',
                widgetPositioning: {
                    horizontal: 'auto',
                    vertical: 'bottom'
                }
            });
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function GetItemReciveQtyDetail(that, id) {
    var text = $(that).text();
    if (text == 'Show Receipts')
        $(that).text('Hide Receipts');
    else
        $(that).text('Show Receipts');
    $("." + id).toggle();
}

function GetItemDetailRemainingQty(Id, itemCodeId, ItemDescription) {

    var _url = '/PurchaseOrder/GetItemDetailRemainingQty';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, itemCodeId: itemCodeId, ItemDescription: ItemDescription },
        success: function (result) {
            $("#ItemDetailRemainingQty").modal('show');
            $("#ItemDetailRemainingQty .modal-title").html("View/Update Quantities");
            $("#ItemDetailRemainingQty .modal-body").html(result);

            $('.datetimepickerReceivedDate').datetimepicker({
                useCurrent: false,
                format: 'MM/DD/YYYY',
                widgetPositioning: {
                    horizontal: 'auto',
                    vertical: 'bottom'
                }
            });
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function handleSelectAllCheckbox(selectAllSelector, rowCheckboxSelector) {
    $(document).on("change", selectAllSelector, function () {
        var isChecked = $(this).is(":checked");

        $(rowCheckboxSelector).each(function () {
            var approvedStatus = $(this).data("approvedstatus");

            // Select only "Pending" rows (ApprovedStatus == 1)
            if (approvedStatus == 1) {
                $(this).prop("checked", isChecked).trigger("change");
            } else if (!isChecked) {
                $(this).prop("checked", false).trigger("change");
            }
        });
    });
}

function GetItemBilledOut(Id, PoNo, PoName) {
    var _url = '/PurchaseOrder/GetItemBilledOut';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, poNo: PoNo, PoName: PoName },
        success: function (result) {
            $("#ItemDetails").modal('show');
            $("#ItemDetails .modal-title").html("Tickets billed out");
            $("#ItemDetails .modal-body").html(result);
            $('.datetimepickerReceivedDate').datetimepicker({
                useCurrent: false,
                format: 'MM/DD/YYYY',
                widgetPositioning: {
                    horizontal: 'auto',
                    vertical: 'bottom'
                }
            });
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

// OLD Batch Detail Popupbox code
////function GetBatchDetail(Id, BatchNo) {
////    var _url = '/PurchaseOrder/GetBatchDetail';
////    $.ajax({
////        url: _url,
////        type: 'POST',
////        data: { id: Id, batchNo: BatchNo },
////        success: function (result) {
////            $("#ItemDetail").modal('show');
////            $("#ItemDetail .modal-title").html("Batch Detail");
////            $("#ItemDetail .modal-body").html(result);
////        },
////        error: function (jqXHR) {
////        },
////        complete: function (jqXHR, status) {
////        }
////    });
////}

function GetPurchaseInvoices(Id, PoNo, PoName) {
    var _url = '/PurchaseOrder/GetPurchaseOrderInvoices';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, poNo: PoNo, PoName: PoName },
        success: function (result) {
            $("#ItemDetail").modal('show');
            $("#ItemDetail .modal-title").html("Purchase Order Invoices");
            $("#ItemDetail .modal-body").html(result);
            $("#ItemDetail #btnUpdateQty").hide();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function POListGridLoadHideColumn(gridName) {
    var _url = '/PurchaseOrder/GetGridColumnDynamic';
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
                    var grid = $("#POListGrid").data("kendoGrid");
                    var ColumnName = item.ColumnName;
                    if (item.IsVisible) {
                        grid.showColumn(ColumnName);
                    } else {
                        grid.hideColumn(ColumnName);
                    }
                });
                var newOrder = response.Data;
                newOrder.unshift({ ColumnName: 'Select' });

                var grid = $("#POListGrid").data("kendoGrid");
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

function POGridLoadHideColumn(gridName, kendoGridName) {
    var _url = '/PurchaseOrder/GetGridColumnDynamic';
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
                    //var grid = $("#POListGrid").data("kendoGrid");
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

function POListGridSaveColumn() {
    var grid = $("#POListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId' || data.ColumnName == 'InvoiceApprovedStatus') {
    //        }
    //        else
    //            arr.push(data);

    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        //if (data.ColumnName != 'PurchaseOrderId' || data.ColumnName != 'InvoiceId' || data.ColumnName != 'InvoiceApprovedStatus') {
    //        if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId' || data.ColumnName == 'InvoiceApprovedStatus') {
    //        }
    //        else
    //            arr.push(data);
    //        //}
    //    }
    //}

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
        var _url = '/PurchaseOrder/SavePOListGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}

function POOpenGridSaveColumn() {
    var grid = $("#POOpenListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId' || data.ColumnName == 'InvoiceApprovedStatus') {
    //        }
    //        else {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId' || data.ColumnName == 'InvoiceApprovedStatus') {
    //        }
    //        else {
    //            arr.push(data);
    //        }
    //    }
    //}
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
        var _url = '/PurchaseOrder/SavePOOpenListGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}

function POReadyToBatchGridSaveColumn() {
    var grid = $("#BatchPOListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    for (var i = 0; i < columns.length; ++i) {
        var data = {};
        if (columns[i].hidden) {
            data.ColumnName = columns[i].field;
            data.DisplayName = columns[i].title;
            data.IsVisible = false;
            if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId' || data.ColumnName == 'InvoiceApprovedStatus') {
            }
            else {
                arr.push(data);
            }
        } else {
            data.ColumnName = columns[i].field;
            data.DisplayName = columns[i].title;
            data.IsVisible = true;
            if (data.ColumnName == 'PurchaseOrderId' || data.ColumnName == 'InvoiceId' || data.ColumnName == 'InvoiceApprovedStatus') {
            }
            else {
                arr.push(data);
            }
        }
    }
    if (arr.length > 0) {
        var _url = '/PurchaseOrder/SavePOReadyToBatchListGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}

function POClosedListGridSaveColumn() {
    var grid = $("#CloseListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'PurchaseOrderId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'PurchaseOrderId') {
    //            arr.push(data);
    //        }
    //    }
    //}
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
        var _url = '/PurchaseOrder/SavePOClosedListGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}

function POArchivedListGridSaveColumn() {
    var grid = $("#POArchivedListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    for (var i = 0; i < columns.length; ++i) {
        var data = {};
        if (columns[i].hidden) {
            data.ColumnName = columns[i].field;
            data.DisplayName = columns[i].title;
            data.IsVisible = false;
            if (data.ColumnName == 'PurchaseOrderId') {
            }
            else
                arr.push(data);

        } else {
            data.ColumnName = columns[i].field;
            data.DisplayName = columns[i].title;
            data.IsVisible = true;
            if (data.ColumnName == 'PurchaseOrderId') {
            }
            else
                arr.push(data);
        }
    }
    if (arr.length > 0) {
        var _url = '/PurchaseOrder/SavePOArchivedListGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response, Status, xhr) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    } else {
        toastr.info("Please select Setup Columns.", "Info");
    }
}
function AddPaymentInfoFromInvoice(invoiceId) {
    var PurchaseOrderId = $('#PurchaseOrderId').val();
    var InvoicePaymentId = invoiceId;
    var _url = '/PurchaseOrder/AddPaymentInfo?PurchaseOrderId=' + PurchaseOrderId + '&InvoicePaymentId=' + InvoicePaymentId;
    $.ajax({
        url: _url,
        type: 'POST',
        success: function (result) {
            $("#AddPaymentInfo").modal('show');
            $("#AddPaymentInfo .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
};

/*$(document).on("click", "#btnAddPaymentInfo", function (e) {*/
$(document).on("click", ".btnAddPaymentInfo", function (e) {
    var PurchaseOrderId = $('#PurchaseOrderId').val();
    var InvoicePaymentId = $('#InvoicePaymentId').val();
    var _url = '/PurchaseOrder/AddPaymentInfo?PurchaseOrderId=' + PurchaseOrderId + '&InvoicePaymentId=' + InvoicePaymentId;
    $.ajax({
        url: _url,
        type: 'POST',
        success: function (result) {
            $("#AddPaymentInfo").modal('show');
            $("#AddPaymentInfo .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

$(document).on("change", "#formPurchaseOrder #VendorId", function (e) {
    var vendorId = $(this).val();
    if (vendorId != undefined && vendorId == "-1") {
        $("#CustSideModal").modal('show');
        var _url = '/PurchaseOrder/AddVendor';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $("#VendorSideModal").modal('show');
                $("#VendorSideModal .modal-title").html("Add Vendor");
                $("#dvvendorhtml").html(result);

                if ($('#PaymentCycleIdValue').val() == '') {
                    $('#PaymentCycleId').val('');
                }
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    }
});

$(document).on("submit", "#formItemCodes", function (e) {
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
    e.preventDefault();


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
                isAddOnFlyItem = true;

                var newItem = new Option($("#VendorSideModal #ItemName").val(), res.Data, false, true);

                var $dropdown = $(currentControl);

                // Ensure Select2 is initialized before appending
                if ($dropdown.hasClass("select2-hidden-accessible")) {
                    console.log("Appending new item...");
                    $dropdown.append(newItem).trigger("change");
                } else {
                    console.log("Select2 not initialized, initializing now...");
                    $dropdown.select2();
                    $dropdown.append(newItem).trigger("change");
                }
                $("#VendorSideModal #ItemName").val('');
                $("#VendorSideModal #ItemCodeName").val('');
                $("#VendorSideModal #ItemDescription").val('');
                $("#VendorSideModal").modal('hide');

                toastr.success(res.Message, "Success");
            } else if (res.Code == 201) {
                isAddOnFlyItem = true;
                var newItem = new Option($("#VendorSideModal #ItemName").val(), res.Data, false, true);

                var $dropdown = $(currentControl);

                // Ensure Select2 is initialized before appending
                if ($dropdown.hasClass("select2-hidden-accessible")) {
                    console.log("Appending new item...");
                    $dropdown.append(newItem).trigger("change");
                } else {
                    console.log("Select2 not initialized, initializing now...");
                    $dropdown.select2();
                    $dropdown.append(newItem).trigger("change");
                }
                $("#VendorSideModal #ItemName").val('');
                $("#VendorSideModal #ItemCodeName").val('');
                $("#VendorSideModal #ItemDescription").val('');
                $("#VendorSideModal").modal('hide');

                toastr.success(res.Message, "Success");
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

function ItemCodesalidation() {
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
}

$(document).on("change", "#VendorSideModal #PaymentCycleId", function (e) {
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
});

var newPaymentTermOptions = [];

$(document).on("submit", "#formAddPaymentTerm", function (e) {
    PaymentTermValidation();

    var lastValPc = $("#PaymentTermPopUp #PaymentTermName").val();
    if (parseInt($("#VendorSideModal #Id").val()) == 0 && newPaymentTermOptions.includes(lastValPc)) {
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
                $("#VendorSideModal #PaymentCycleId").append(optionAddhtml);
                if (parseInt($("#Id").val()) > 0) {
                    $("#VendorSideModal #PaymentCycleId").val(res.Data);
                }
                else {
                    var lastVal = $('#VendorSideModal #PaymentCycleId option:last').text().trim();
                    newPaymentTermOptions.push(lastVal);
                    $("#VendorSideModal #PaymentCycleId option:contains(" + lastVal + ")").attr('selected', 'selected');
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

var newVendorOptions = [];
$(document).on("submit", "#formAddVendor", function (e) {
    var lastValPc = $("#formAddVendor #VendorName").val();
    if (parseInt($("#VendorSideModal #Id").val()) == 0 && newVendorOptions.includes(lastValPc)) {
        toastr.info("Vendor already exist!", "Validation");
        return false;
    }

    var selectedValPt = $('#VendorSideModal #PaymentCycleId option:selected').text();
    $("#PaymentTermSelectedOption").val(selectedValPt);
    var newPaymentTerms = newPaymentTermOptions.join("|");
    $("#NewPaymentTerms").val(newPaymentTerms);

    VendorValidation();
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
                var optionAddhtml = "<option value = '" + res.Data + "'>" + $("#VendorSideModal #VendorName").val() + " </option>";
                $("#VendorSideModal #VendorName").val('');
                $("#VendorSideModal").modal('hide');
                newPaymentTermOptions = [];
                $("#formPurchaseOrder #VendorId").append(optionAddhtml);
                if (parseInt($("#Id").val()) > 0)
                    $("#formPurchaseOrder #VendorId").val(res.Data);
                else {
                    var lastVal = $('#formPurchaseOrder #VendorId option:last').text().trim();
                    newVendorOptions.push(lastVal);
                    $("#formPurchaseOrder #VendorId option:contains(" + lastVal + ")").attr('selected', 'selected');
                }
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

function VendorValidation() {
    $("#formAddVendor").validate({
        ignore: "",
        rules: {
            VendorID: { required: true, maxlength: 100 },
            VendorName: { required: true, maxlength: 100 },
            Status: { required: true },
            Email: { required: true, email: true, maxlength: 100 },
            Password: { required: true }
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

function POInvoicePaymentInfoValidation() {
    $("#formPOInvoicePaymentInfo").validate({
        rules: {
            PaymentMethodId: { required: true },
            PaymentDate: { required: true },
            DueDate: { required: true },
            ConfirmationNo: { required: true },
            Amount: { required: true },
            ReferenceNumber: { required: true },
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

function ReadParamPaymentInfoTransport() {
    var SearchText = document.getElementById('SearchPaymentInfoText').value;
    var PurchaseOrderId = $('#PurchaseOrderId').val();
    var InvoicePaymentId = $('#InvoicePaymentId').val();
    return {
        PurchaseOrderId: PurchaseOrderId,
        InvoicePaymentId: InvoicePaymentId,
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}
function SearchPaymentInfo() {
    if (document.getElementById('SearchPaymentInfoText').value != null && document.getElementById('SearchPaymentInfoText').value.trim() != '') {
        $("#PaymentInfoGrd").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchPaymentInfoText").keypress(function (event) {
    if (event.which == 13) {
        SearchPaymentInfo();
    }
});
function ClearPaymentInfoSearch() {
    $("#SearchPaymentInfoText").val('');
    ClearAllFilters("PaymentInfoGrd");
}

$(document).on("click", "#btnCancel", function (e) {
    $("#AddPaymentInfo").modal('hide');
});

function PaymentInfoApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-common-PaymentInfo").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#lblReason").text("Approve Reason ")
        $("#modal-common-PaymentInfo .modal-title").text("Approve Reason");
        return;
    }
    var statuscode = 2;
    var _url = '/PurchaseOrder/PaymentInfoChangeApprovedStatus';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#PaymentInfoGrd').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}


function PaymentInfoReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common-PaymentInfo").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#modal-common-PaymentInfo .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/PurchaseOrder/PaymentInfoChangeApprovedStatus';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#PaymentInfoGrd').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}


$(document).on("click", "#btnOkPaymentInfo", function (e) {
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
    var _url = '/PurchaseOrder/PaymentInfoChangeApprovedStatus';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                $('#PaymentInfoGrd').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                $("#modal-common-PaymentInfo").modal('hide');
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-common-PaymentInfo").modal('hide');
});

function deletePaymentInfo(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/PurchaseOrder/DeletePaymentInfo?paymentInfoId=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#PaymentInfoGrd').data('kendoGrid').dataSource.read();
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

function EditPaymentInfo(Id) {
    var _url = '/PurchaseOrder/EditPaymentInfo';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { paymentInfoId: Id },
        success: function (result) {
            $("#AddPaymentInfo").modal('show');
            $("#AddPaymentInfo .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function triggerFileInput() {
    document.getElementById("attachfileInput").click();
}

function addFilesToQueue(files) {
    for (let file of files) {
        if (file.type === 'application/pdf') {
            fileQueue.push(file);
        } else {
            alert('Only PDF files are allowed.');
        }
    }
    if (fileQueue.length > 0) {
        uploadFiles();
    }
}

function uploadFiles() {

    /*const files = document.getElementById("fileInput").files;*/
    if (fileQueue.length > 0) {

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
        $("#documentViewer").html('');
        $("#documentViewer").html(html);

        $("#pdfViewerAddMode").removeClass('d-none');
        $("#divShowAttchFileNames").removeClass('d-none');

        var file = fileQueue[0];

        if (file && file.type === "application/pdf") {
            var reader = new FileReader();

            // When the file is read successfully, display it in the iframe
            reader.onload = function (e) {
                var iframe = document.getElementById("embedJobsheet");
                iframe.src = e.target.result + "#toolbar=0"; // Use the data URL from FileReader
            };

            reader.readAsDataURL(file);
        }

        $("#dropAreaAttach").addClass('d-none');

        // Display the names of the remaining files
        var html = "";
        var index = 0;

        fileQueue.forEach(file => {
            html += `<div class="d-flex" style="padding:2px">
                          <h6 class="w-100 cursor-pointer attchfilename" onclick="updateIframeSrcFromQueue(${index++},this)" ">${file.name}</h6>
                     </div>`;
        });
        $("#divShowAttchFileNames").append(html);

        $('#divShowAttchFileNames h6:first').addClass('selected-item');


        const formData = new FormData();

        fileQueue.forEach(file => {
            formData.append('files', file);
        });

        formData.append("invoiceId", $("#InvoiceId").val())
        $.ajax({
            type: "POST",
            processData: false,
            contentType: false,
            data: formData,
            url: '/PurchaseOrder/SavePOInvoiceWithFiles',
            success: function (res) {
                if (res.Code == 200) {
                    toastr.success(res.Message, "Success");
                    $(".divNewAttachement").addClass('d-none');
                    $('#documentViewer').removeClass('d-none');
                    /*location.reload();*/
                }
                else {
                    toastr.error(res.Message, "Error");
                }
            },
            error: function (e) {
                toastr.error("Server get error response.", "Error");
            }
        });

    } else {
        toastr.error("No files selected to save!", "Error");
    }
}

$(document).ready(function () {
    isResizing = false;
    var startY, startHeight;

    $(".grid-resizer").on("mousedown", startResize);
    $(document).on("mousemove", doResize);
    $(document).on("mouseup", stopResize);

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });



    handleSelectAllCheckbox(".checkAllRows", ".row-checkbox");
    // applyPOListColumnVisibility();
    //applyPOOpenListColumnVisibility();
    updateButtonState();

    $("#CustomerId").select2();
    $("#VendorId").select2();
    $("#LeaseLocationId").select2();
    $("#CustomerForemanId").select2();

    const dragArea = document.getElementById('dropAreaAttach');
    const fileInput = document.getElementById('attachfileInput');

    if (dragArea != null && $("#dropAreaAttach").length > 0) {
        dragArea.addEventListener('dragover', (event) => {
            event.preventDefault();
            dragArea.classList.add('drag-over');
        });

        dragArea.addEventListener('dragleave', () => {
            dragArea.classList.remove('drag-over');
        });

        dragArea.addEventListener('drop', (event) => {
            event.preventDefault();
            dragArea.classList.remove('drag-over');
            const files = event.dataTransfer.files;
            addFilesToQueue(files);
        });

        fileInput.addEventListener('change', () => {
            const files = fileInput.files;
            addFilesToQueue(files);
        });

        fileInput.addEventListener('click', () => fileInput.click());
    }


    var isAddOnFlyItem = false;

    $(document).on("focus", "#formPurchaseOrder .ItemDescription", function (e) {
        if (!isAddOnFlyItem) {
            var $this = $(this);
            $(this).removeAttr('aria-hidden');
            var vendorId = $("#VendorId").val();
            if (vendorId == '') return;

            // Check if Select2 is already initialized
            if (!$this.data("select2")) {
                // Temporarily disable the global ajaxStart and ajaxComplete handlers
                //$(document).off('ajaxStart');
                //$(document).off('ajaxComplete');

                // Initialize Select2 with AJAX
                $(this).select2({
                    placeholder: "-- Select --",
                    ajax: {
                        url: '/PurchaseOrder/GetPODetailItems',
                        dataType: 'json',
                        delay: 250,
                        data: function (params) {
                            return {
                                searchTerm: params.term,
                                page: params.page || 1,
                                vendorId: vendorId
                            };
                        },
                        // Show the loader before the request is sent
                        beforeSend: function () {
                            $('#divLoading').hide();
                        },
                        // Hide the loader after the request completes
                        complete: function (xhr) {
                            if (xhr.status == 401) {
                                location.reload(true);
                            }
                            hideLoader();  // Hide the loader after the request completes
                        },
                        processResults: function (data) {
                            return {
                                results: data.results,
                                pagination: {
                                    more: data.pagination ? data.pagination.more : false
                                }
                            };
                        }
                    },

                    minimumInputLength: 0,
                    width: 'resolve',
                    dropdownParent: $('#dropdown-container'),
                    templateResult: function (item) {
                        // Customize how results appear in the dropdown
                        if (!item.id) {
                            return item.text; // For the placeholder
                        }
                        const category = item.category ? item.category : ''; // Show blank if category is null
                        const bundle = item.isbundle;
                        return $(` 
                        <div style="display: flex; justify-content: space-between;">
                            <span data-bundle="${bundle}">${item.text}</span>
                            <small class="text-muted">${category}</small>
                        </div>
                    `);
                    },
                    templateSelection: function (item) {
                        // Customize how selected item appears
                        if (!item.id) {
                            return item.text; // For the placeholder
                        }
                        return `${item.text}`;
                    }
                });

                // Open the Select2 dropdown only after the initialization
                setTimeout(function () {
                    $this.select2("open");
                }, 10);
            }
        }
    });



    $('.datetimepickerReceivedDate').datetimepicker({
        useCurrent: false,
        format: 'MM/DD/YYYY',
        widgetPositioning: {
            horizontal: 'auto',
            vertical: 'bottom'
        }
    });
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    $(document).on("click", "#PaymentInfoTab", function (e) {
        var _url = '/PurchaseOrder/GetPaymentInfoGrd';
        $.ajax({
            url: _url,
            type: 'POST',
            success: function (result) {
                $('#tblInvoicePaymentInfo').empty();
                $('#tblInvoicePaymentInfo').append(result);
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $(document).on("submit", "#formPOInvoicePaymentInfo", function (e) {
        POInvoicePaymentInfoValidation();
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
                    $("#AddPaymentInfo").modal('hide');
                    //window.location.href = "/PurchaseOrder/SaveOrUpdatePaymentInfo";
                    if ($('#PaymentInfoGrd').data('kendoGrid') != undefined) {
                        $('#PaymentInfoGrd').data('kendoGrid').dataSource.read();
                    }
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

    POGridLoadHideColumn('POList', 'POListGrid');
    POGridLoadHideColumn('POOpenList', 'POOpenListGrid');
    //POGridLoadHideColumn('POReadyToBatchList', 'BatchPOListGrid');
    ////POGridLoadHideColumn('POBatchList', 'SendToBillListGrid');
    POGridLoadHideColumn('POClosedList', 'CloseListGrid');
    ////POGridLoadHideColumn('InvoiceOnHoldList', 'InvoicesOnHoldListGrid');
    ////POGridLoadHideColumn('InvoiceReadyToBatchList', 'InvoicesReadyToBatchListGrid');

    POGridLoadHideColumn('POArchivedList', 'POArchivedListGrid');

    $(document).on("change", "#columnamePOList", function (e) {
        applyPOListColumnVisibility();
    });

    function applyPOListColumnVisibility() {
        var grid = $("#POListGrid").data("kendoGrid");
        var ColumnName = $("#columnamePOList").val();
        if (findValueInArray("Request Date", ColumnName)) {
            grid.showColumn("RequestDate");
        }
        else {
            grid.hideColumn("RequestDate");
        }
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("PO Name", ColumnName)) {
            grid.showColumn("POName");
        }
        else {
            grid.hideColumn("POName");
        }
        if (findValueInArray("PO Type", ColumnName)) {
            grid.showColumn("PORecurringTypeName");
        }
        else {
            grid.hideColumn("PORecurringTypeName");
        }
        if (findValueInArray("Action", ColumnName)) {
            grid.showColumn("Action");
        }
        else {
            grid.hideColumn("Action");
        }
        if (findValueInArray("Billable", ColumnName)) {
            grid.showColumn("BillableTypeName");
        }
        else {
            grid.hideColumn("BillableTypeName");
        }
        if (findValueInArray("Billed", ColumnName)) {
            grid.showColumn("Billed");
        }
        else {
            grid.hideColumn("Billed");
        }
        if (findValueInArray("Item", ColumnName)) {
            grid.showColumn("Item");
        }
        else {
            grid.hideColumn("Item");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupervisorName");
        }
        else {
            grid.hideColumn("SupervisorName");
        }
        if (findValueInArray("Requestor", ColumnName)) {
            grid.showColumn("RequestorName");
        }
        else {
            grid.hideColumn("RequestorName");
        }
        if (findValueInArray("Assigned to", ColumnName)) {
            grid.showColumn("AssignToName");
        }
        else {
            grid.hideColumn("AssignToName");
        }
        if (findValueInArray("Location", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("Submitted By", ColumnName)) {
            grid.showColumn("SubmittedBy");
        }
        else {
            grid.hideColumn("SubmittedBy");
        }
        if (findValueInArray("Approved By", ColumnName)) {
            grid.showColumn("ApprovedBy");
        }
        else {
            grid.hideColumn("ApprovedBy");
        }
        if (findValueInArray("Purchase Price ($)", ColumnName)) {
            grid.showColumn("PurchasePrice");
        }
        else {
            grid.hideColumn("PurchasePrice");
        }
        if (findValueInArray("Days Opened", ColumnName)) {
            grid.showColumn("DaysOpened");
        }
        else {
            grid.hideColumn("DaysOpened");
        }
        if (findValueInArray("Invoice Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Invoice #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("Batch #", ColumnName)) {
            grid.showColumn("BatchNo");
        }
        else {
            grid.hideColumn("BatchNo");
        }
        if (findValueInArray("PO Status", ColumnName)) {
            grid.showColumn("POStatusText");
        }
        else {
            grid.hideColumn("POStatusText");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Billable Items Total ($)", ColumnName)) {
            grid.showColumn("BillableItemsCost");
        }
        else {
            grid.hideColumn("BillableItemsCost");
        }
        if (findValueInArray("Tickets billed out", ColumnName)) {
            grid.showColumn("TicketsBilledOut");
        }
        else {
            grid.hideColumn("TicketsBilledOut");
        }

        if (findValueInArray("Billed Out Total ($)", ColumnName)) {
            grid.showColumn("BilledOutTotal");
        }
        else {
            grid.hideColumn("BilledOutTotal");
        }
        if (findValueInArray("Net Profit Margin %", ColumnName)) {
            grid.showColumn("MarkUpPercentage");
        }
        else {
            grid.hideColumn("MarkUpPercentage");
        }
        if (findValueInArray("Net Profit Markup %", ColumnName)) {
            grid.showColumn("NetProfitMarkup");
        }
        else {
            grid.hideColumn("NetProfitMarkup");
        }
        if (findValueInArray("Invoice Received", ColumnName)) {
            grid.showColumn("InvoiceReceived");
        }
        else {
            grid.hideColumn("InvoiceReceived");
        }

        if (findValueInArray("Criteria Status", ColumnName)) {
            grid.showColumn("POCriteriaStatusText");
        }
        else {
            grid.hideColumn("POCriteriaStatusText");
        }

        if (findValueInArray("Reason", ColumnName)) {
            grid.showColumn("Reason");
        }
        else {
            grid.hideColumn("Reason");
        }

        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }

        if (findValueInArray("Customer Representative", ColumnName)) {
            grid.showColumn("CustomerRepresentative");
        }
        else {
            grid.hideColumn("CustomerRepresentative");
        }

        if (findValueInArray("BranchLocation Name", ColumnName)) {
            grid.showColumn("BranchLocationName");
        }
        else {
            grid.hideColumn("BranchLocationName");
        }
    }

    $(document).on("change", "#columnamePOOpenList", function (e) {
        applyPOOpenListColumnVisibility();
    });

    function applyPOOpenListColumnVisibility() {
        var grid = $("#POOpenListGrid").data("kendoGrid");
        var ColumnName = $("#columnamePOOpenList").val();
        if (findValueInArray("Request Date", ColumnName)) {
            grid.showColumn("RequestDate");
        }
        else {
            grid.hideColumn("RequestDate");
        }
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("PO Type", ColumnName)) {
            grid.showColumn("PORecurringTypeName");
        }
        else {
            grid.hideColumn("PORecurringTypeName");
        }
        if (findValueInArray("PO Name", ColumnName)) {
            grid.showColumn("POName");
        }
        else {
            grid.hideColumn("POName");
        }
        if (findValueInArray("Action", ColumnName)) {
            grid.showColumn("Action");
        }
        else {
            grid.hideColumn("Action");
        }
        if (findValueInArray("Billable", ColumnName)) {
            grid.showColumn("BillableTypeName");
        }
        else {
            grid.hideColumn("BillableTypeName");
        }
        if (findValueInArray("Billed", ColumnName)) {
            grid.showColumn("Billed");
        }
        else {
            grid.hideColumn("Billed");
        }
        if (findValueInArray("Item", ColumnName)) {
            grid.showColumn("Item");
        }
        else {
            grid.hideColumn("Item");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupervisorName");
        }
        else {
            grid.hideColumn("SupervisorName");
        }
        if (findValueInArray("Requestor", ColumnName)) {
            grid.showColumn("RequestorName");
        }
        else {
            grid.hideColumn("RequestorName");
        }
        if (findValueInArray("Assigned to", ColumnName)) {
            grid.showColumn("AssignedTo");
        }
        else {
            grid.hideColumn("AssignedTo");
        }
        if (findValueInArray("Location", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("Submitted By", ColumnName)) {
            grid.showColumn("SubmittedBy");
        }
        else {
            grid.hideColumn("SubmittedBy");
        }
        if (findValueInArray("Approved By", ColumnName)) {
            grid.showColumn("ApprovedBy");
        }
        else {
            grid.hideColumn("ApprovedBy");
        }
        if (findValueInArray("Purchase Price ($)", ColumnName)) {
            grid.showColumn("PurchasePrice");
        }
        else {
            grid.hideColumn("PurchasePrice");
        }
        if (findValueInArray("Days Opened", ColumnName)) {
            grid.showColumn("DaysOpened");
        }
        else {
            grid.hideColumn("DaysOpened");
        }
        if (findValueInArray("Invoice Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Invoice #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("Batch #", ColumnName)) {
            grid.showColumn("BatchNo");
        }
        else {
            grid.hideColumn("BatchNo");
        }
        if (findValueInArray("PO Status", ColumnName)) {
            grid.showColumn("POStatusText");
        }
        else {
            grid.hideColumn("POStatusText");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Billable Items Total ($)", ColumnName)) {
            grid.showColumn("BillableItemsCost");
        }
        else {
            grid.hideColumn("BillableItemsCost");
        }
        if (findValueInArray("Tickets billed out", ColumnName)) {
            grid.showColumn("TicketsBilledOut");
        }
        else {
            grid.hideColumn("TicketsBilledOut");
        }

        if (findValueInArray("Billed Out Total ($)", ColumnName)) {
            grid.showColumn("BilledOutTotal");
        }
        else {
            grid.hideColumn("BilledOutTotal");
        }
        if (findValueInArray("Net Profit Margin %", ColumnName)) {
            grid.showColumn("MarkUpPercentage");
        }
        else {
            grid.hideColumn("MarkUpPercentage");
        }
        if (findValueInArray("Net Profit Markup %", ColumnName)) {
            grid.showColumn("NetProfitMarkup");
        }
        else {
            grid.hideColumn("NetProfitMarkup");
        }
        if (findValueInArray("Invoice Received", ColumnName)) {
            grid.showColumn("InvoiceReceived");
        }
        else {
            grid.hideColumn("InvoiceReceived");
        }

        if (findValueInArray("Criteria Status", ColumnName)) {
            grid.showColumn("POCriteriaStatusText");
        }
        else {
            grid.hideColumn("POCriteriaStatusText");
        }

        if (findValueInArray("Reason", ColumnName)) {
            grid.showColumn("Reason");
        }
        else {
            grid.hideColumn("Reason");
        }

        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }

        if (findValueInArray("Customer Representative", ColumnName)) {
            grid.showColumn("CustomerRepresentative");
        }
        else {
            grid.hideColumn("CustomerRepresentative");
        }

        if (findValueInArray("BranchLocation Name", ColumnName)) {
            grid.showColumn("BranchLocationName");
        }
        else {
            grid.hideColumn("BranchLocationName");
        }
    }

    $(document).on("change", "#columnamePOReadyToBatchList", function (e) {
        var grid = $("#BatchPOListGrid").data("kendoGrid");
        var ColumnName = $("#columnamePOReadyToBatchList").val();
        if (findValueInArray("Request Date", ColumnName)) {
            grid.showColumn("RequestDate");
        }
        else {
            grid.hideColumn("RequestDate");
        }
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("PO Type", ColumnName)) {
            grid.showColumn("PORecurringTypeName");
        }
        else {
            grid.hideColumn("PORecurringTypeName");
        }
        if (findValueInArray("Action", ColumnName)) {
            grid.showColumn("Action");
        }
        else {
            grid.hideColumn("Action");
        }
        if (findValueInArray("Billable", ColumnName)) {
            grid.showColumn("BillableTypeName");
        }
        else {
            grid.hideColumn("BillableTypeName");
        }
        if (findValueInArray("Billed", ColumnName)) {
            grid.showColumn("Billed");
        }
        else {
            grid.hideColumn("Billed");
        }
        if (findValueInArray("Item", ColumnName)) {
            grid.showColumn("Item");
        }
        else {
            grid.hideColumn("Item");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupervisorName");
        }
        else {
            grid.hideColumn("SupervisorName");
        }
        if (findValueInArray("Requestor", ColumnName)) {
            grid.showColumn("RequestorName");
        }
        else {
            grid.hideColumn("RequestorName");
        }
        if (findValueInArray("Assigned to", ColumnName)) {
            grid.showColumn("AssignedTo");
        }
        else {
            grid.hideColumn("AssignedTo");
        }
        if (findValueInArray("Location", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("Submitted By", ColumnName)) {
            grid.showColumn("SubmittedBy");
        }
        else {
            grid.hideColumn("SubmittedBy");
        }
        if (findValueInArray("Approved By", ColumnName)) {
            grid.showColumn("ApprovedBy");
        }
        else {
            grid.hideColumn("ApprovedBy");
        }
        if (findValueInArray("Received Date", ColumnName)) {
            grid.showColumn("ReceivedDate");
        }
        else {
            grid.hideColumn("ReceivedDate");
        }
        if (findValueInArray("Invoice Total ($)", ColumnName)) {
            grid.showColumn("InvoiceAmount");
        }
        else {
            grid.hideColumn("InvoiceAmount");
        }
        if (findValueInArray("Purchase Price ($)", ColumnName)) {
            grid.showColumn("PurchasePrice");
        }
        else {
            grid.hideColumn("PurchasePrice");
        }
        if (findValueInArray("Days Opened", ColumnName)) {
            grid.showColumn("DaysOpened");
        }
        else {
            grid.hideColumn("DaysOpened");
        }
        if (findValueInArray("Invoice Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Invoice #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("Batch #", ColumnName)) {
            grid.showColumn("BatchNo");
        }
        else {
            grid.hideColumn("BatchNo");
        }
        if (findValueInArray("PO Status", ColumnName)) {
            grid.showColumn("POStatusText");
        }
        else {
            grid.hideColumn("POStatusText");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Billable Items Total ($)", ColumnName)) {
            grid.showColumn("BillableItemsCost");
        }
        else {
            grid.hideColumn("BillableItemsCost");
        }
        if (findValueInArray("Tickets billed out", ColumnName)) {
            grid.showColumn("TicketsBilledOut");
        }
        else {
            grid.hideColumn("TicketsBilledOut");
        }

        if (findValueInArray("Billed Out Total ($)", ColumnName)) {
            grid.showColumn("BilledOutTotal");
        }
        else {
            grid.hideColumn("BilledOutTotal");
        }
        if (findValueInArray("Net Profit Margin %", ColumnName)) {
            grid.showColumn("MarkUpPercentage");
        }
        else {
            grid.hideColumn("MarkUpPercentage");
        }
        if (findValueInArray("Net Profit Markup %", ColumnName)) {
            grid.showColumn("NetProfitMarkup");
        }
        else {
            grid.hideColumn("NetProfitMarkup");
        }
        if (findValueInArray("Invoice Received", ColumnName)) {
            grid.showColumn("InvoiceReceived");
        }
        else {
            grid.hideColumn("InvoiceReceived");
        }

        if (findValueInArray("Criteria Status", ColumnName)) {
            grid.showColumn("POCriteriaStatusText");
        }
        else {
            grid.hideColumn("POCriteriaStatusText");
        }

        if (findValueInArray("Reason", ColumnName)) {
            grid.showColumn("Reason");
        }
        else {
            grid.hideColumn("Reason");
        }
    });

    $(document).on("change", "#columnamePOClosedList", function (e) {
        var grid = $("#CloseListGrid").data("kendoGrid");
        var ColumnName = $("#columnamePOClosedList").val();
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("Item", ColumnName)) {
            grid.showColumn("Item");
        }
        else {
            grid.hideColumn("Item");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("PO Name", ColumnName)) {
            grid.showColumn("POName");
        }
        else {
            grid.hideColumn("POName");
        }
        if (findValueInArray("Total Price ($)", ColumnName)) {
            grid.showColumn("TotalPrice");
        }
        else {
            grid.hideColumn("TotalPrice");
        }
        if (findValueInArray("Markup %", ColumnName)) {
            grid.showColumn("MarkUp");
        }
        else {
            grid.hideColumn("MarkUp");
        }
        if (findValueInArray("Requested Date", ColumnName)) {
            grid.showColumn("RequestedDate");
        }
        else {
            grid.hideColumn("RequestedDate");
        }
        if (findValueInArray("Invoice Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("Received Date", ColumnName)) {
            grid.showColumn("ReceivedDate");
        }
        else {
            grid.hideColumn("ReceivedDate");
        }
        if (findValueInArray("Invoice Approval Date", ColumnName)) {
            grid.showColumn("InvoiceApprovalDate");
        }
        else {
            grid.hideColumn("InvoiceApprovalDate");
        }
        if (findValueInArray("Batch Date", ColumnName)) {
            grid.showColumn("BatchDate");
        }
        else {
            grid.hideColumn("BatchDate");
        }
        if (findValueInArray("Batch Approval Date", ColumnName)) {
            grid.showColumn("BatchApprovalDate");
        }
        else {
            grid.hideColumn("BatchApprovalDate");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }

        if (findValueInArray("Customer Representative", ColumnName)) {
            grid.showColumn("CustomerRepresentative");
        }
        else {
            grid.hideColumn("CustomerRepresentative");
        }

        if (findValueInArray("BranchLocation Name", ColumnName)) {
            grid.showColumn("BranchLocationName");
        }
        else {
            grid.hideColumn("BranchLocationName");
        }
    });

    $(document).on("change", "#columnamePOArchivedList", function (e) {
        var grid = $("#POArchivedListGrid").data("kendoGrid");
        var ColumnName = $("#columnamePOArchivedList").val();
        if (findValueInArray("Request Date", ColumnName)) {
            grid.showColumn("RequestDate");
        }
        else {
            grid.hideColumn("RequestDate");
        }
        if (findValueInArray("PO #", ColumnName)) {
            grid.showColumn("PurchaseOrderNo");
        }
        else {
            grid.hideColumn("PurchaseOrderNo");
        }
        if (findValueInArray("PO Type", ColumnName)) {
            grid.showColumn("PORecurringTypeName");
        }
        else {
            grid.hideColumn("PORecurringTypeName");
        }
        if (findValueInArray("Action", ColumnName)) {
            grid.showColumn("Action");
        }
        else {
            grid.hideColumn("Action");
        }
        if (findValueInArray("Billable", ColumnName)) {
            grid.showColumn("BillableTypeName");
        }
        else {
            grid.hideColumn("BillableTypeName");
        }
        if (findValueInArray("Billed", ColumnName)) {
            grid.showColumn("Billed");
        }
        else {
            grid.hideColumn("Billed");
        }
        if (findValueInArray("Item", ColumnName)) {
            grid.showColumn("Item");
        }
        else {
            grid.hideColumn("Item");
        }
        if (findValueInArray("Vendor", ColumnName)) {
            grid.showColumn("VendorName");
        }
        else {
            grid.hideColumn("VendorName");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupervisorName");
        }
        else {
            grid.hideColumn("SupervisorName");
        }
        if (findValueInArray("Requestor", ColumnName)) {
            grid.showColumn("RequestorName");
        }
        else {
            grid.hideColumn("RequestorName");
        }
        if (findValueInArray("Assigned to", ColumnName)) {
            grid.showColumn("AssignedTo");
        }
        else {
            grid.hideColumn("AssignedTo");
        }
        if (findValueInArray("Location", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("Approved By", ColumnName)) {
            grid.showColumn("ApprovedBy");
        }
        else {
            grid.hideColumn("ApprovedBy");
        }
        if (findValueInArray("Purchase Price ($)", ColumnName)) {
            grid.showColumn("PurchasePrice");
        }
        else {
            grid.hideColumn("PurchasePrice");
        }
        if (findValueInArray("Tickets billed out", ColumnName)) {
            grid.showColumn("TicketsBilledOut");
        }
        else {
            grid.hideColumn("TicketsBilledOut");
        }
        if (findValueInArray("Net Profit Margin %", ColumnName)) {
            grid.showColumn("MarkUpPercentage");
        }
        else {
            grid.hideColumn("MarkUpPercentage");
        }
        if (findValueInArray("Invoice Received", ColumnName)) {
            grid.showColumn("InvoiceReceived");
        }
        else {
            grid.hideColumn("InvoiceReceived");
        }

        if (findValueInArray("Reason", ColumnName)) {
            grid.showColumn("Reason");
        }
        else {
            grid.hideColumn("Reason");
        }
    });


    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#POListGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

    $('.checkAllList').change(function () {
        if ($(this).prop('checked')) {
            $('tbody tr td input[type="checkbox"]').each(function () {
                $(this).prop('checked', true);
            });
        } else {
            $('tbody tr td input[type="checkbox"]').each(function () {
                $(this).prop('checked', false);
            });
        }
    });

});


function startResize(e) {
    isResizing = true;
    startY = e.clientY;
    startHeight = $("#po-list-wrapper").height();

    // Prevent text selection while dragging
    $("body").css("user-select", "none");
}

function doResize(e) {
    if (isResizing) {
        var newHeight = startHeight + (e.clientY - startY);

        // Apply min/max height limits
        if (newHeight >= 300 /*&& newHeight <= 800*/) {
            $("#po-list-wrapper").height(newHeight);
            $("#POListGrid").height(newHeight - 10);
            resizeKendoGrid();
            $(".grid-resizer").css("top", newHeight - 30 + "px");
        }
    }
}

function stopResize() {
    isResizing = false;
    $("body").css("user-select", "auto"); // Restore text selection
}

function resizeKendoGrid() {
    var grid = $("#POListGrid").data("kendoGrid");
    if (grid) {
        var $wrapper = $("#po-list-wrapper");
        var wrapperHeight = $wrapper.height(); // Get new wrapper height
        var headerHeight = $wrapper.find(".k-grid-header").outerHeight() || 0; // Scoped header height
        var pagerHeight = $wrapper.find(".k-grid-pager").outerHeight() || 50;  // Scoped pager height

        var newContentHeight = wrapperHeight - headerHeight - pagerHeight;

        $wrapper.find(".k-grid-content").css({
            "height": newContentHeight + "px",
            "overflow-y": "auto"
        });

        grid.resize();
    }
}


//Super Admin All Checked PO Approve / Reject 
function AllPOApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#POListGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        console.log("DataItem", dataItem)
        if (dataItem.ApprovedStatus === 1) {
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
                    url: '/PurchaseOrder/PurchaseOrderApproveReject',
                    data: { poidS: idSArr, status: status },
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
        toastr.info("Please select at least one Purchase Order.", "Validation");
    }
}


//Super Admin All Checked PO Approve / Reject 
function AllINVApproveOrReject(status) {
    var idSArr = [];
    idSArr = $("input:checkbox:checked", "#tblInv").map(function () {
        return $(this).val();
    }).get();

    var index = idSArr.indexOf('on'); // get index if value found otherwise -1

    if (index > -1) { //if found
        idSArr.splice(index, 1);
    }

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/PurchaseOrder/InvoiceApproveReject',
                    data: { invidS: idSArr, status: status },
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            toastr.error(res.Msg, "Error");
                        }
                        location.reload();
                        $("#InvoiceDetailTab").trigger('click');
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
        toastr.info("Please select at least one Bill.", "Validation");
    }

}
//$('#datetimepickerReceivedDate').datetimepicker({
//    useCurrent: false,
//    format: 'MM/DD/YYYY',
//    widgetPositioning: {
//        horizontal: 'auto',
//        vertical: 'bottom'
//    }
//});

$(document).on("click", "#btnUpdateQty", function (e) {
    var isValid = false;
    var arr = new Array();
    $('.tblpoitem tbody tr').each(function () {
        var data = {};
        var ReceivedQty = $(this).closest('tr').find('.ReceivedQty').val();
        var Qty = $(this).closest('tr').find('.Qty').val();
        if (parseInt(ReceivedQty) > parseInt(Qty)) {
            isValid = true;
        }
        data.PurchaseOrderDetailId = $(this).closest('tr').find('.PurchaseOrderDetailId').val();
        data.ReceivedQty = $(this).closest('tr').find('.ReceivedQty').val();
        arr.push(data);
    })
    if (isValid) {
        toastr.info("Received Quantity cannot be more than Original Quantity!");
        return;
    }
    var _url = '/PurchaseOrder/UpdateItemDetailReceivedQty';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { models: arr },
        success: function (result) {
            if (result.Code == 200) {
                toastr.success(result.Message);
                $("#ItemDetail").modal('hide');
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
            }
            else {
                toastr.error(result.Message);
                $("#ItemDetail").modal('hide');
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
            }
        },
        error: function (jqXHR) {
            $("#ItemDetail").modal('hide');
        },
        complete: function (jqXHR, status) {
            $("#ItemDetail").modal('hide');
        }
    });
});

$(document).on("click", "#btnRecivedQty", function (e) {
    var arr = new Array();
    $('.tblPoItemQty tbody tr').each(function () {
        var data = {};
        data.Id = $(this).closest('tr').find('.Id').val();
        data.PurchaseOrderId = $(this).closest('tr').find('.PurchaseOrderId').val();
        data.ReceivedDate = $(this).closest('tr').find('.ReceivedDate').val();
        data.ItemCodeId = $(this).closest('tr').find('.ItemCodeId').val();
        data.ReceivedBy = $(this).closest('tr').find('.ReceivedBy').val();
        arr.push(data);
    })
    var _url = '/PurchaseOrder/SavePurchaseItemDetailReceivedQty';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { models: arr },
        success: function (result) {
            if (result.Code == 200) {
                toastr.success(result.Message);
                $("#ItemDetailRemainingQty").modal('hide');
                $("#ItemDetail").modal('hide');
            }
            else {
                toastr.error(result.Message);
                $("#ItemDetailRemainingQty").modal('hide');
                $("#ItemDetail").modal('hide');
            }
        },
        error: function (jqXHR) {
            $("#ItemDetailRemainingQty").modal('hide');
            $("#ItemDetail").modal('hide');
        },
        complete: function (jqXHR, status) {
            $("#ItemDetailRemainingQty").modal('hide');
            $("#ItemDetail").modal('hide');
        }
    });
});


$('#datetimepickerReleasePO').datetimepicker({
    useCurrent: false,
    format: 'MM/DD/YYYY'
});

$("#ItemListIds").removeClass("ignore");
$(document).on("submit", "#formReleasePurchaseOrder", function (e) {
    ReleasePurchaseOrderValidation();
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
                //window.location.href = "/PurchaseOrder/Index?isListlocation=No";
                window.location.href = "/PurchaseOrder/Index?isListlocation=No#parentHorizontalTab2";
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



function ReleasePurchaseOrderValidation() {
    $("#formReleasePurchaseOrder").validate({
        ignore: ".ignore",
        rules: {
            ReleaseDate: { required: true },
            ItemListIds: { required: true },
            HauledById: { required: true },
            ReleaseGLCodeId: { required: true }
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

// SuperAdmin only Grid approve /reject
function PurchaseOrderApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }

    var statuscode = 2;
    var _url = '/PurchaseOrder/PurchaseOrderApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { poidS: Id, status: statuscode },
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
    $('#POListGrid').data('kendoGrid').dataSource.read();
    $('#POOpenListGrid').data('kendoGrid').dataSource.read();
}

// SuperAdmin only Grid approve /reject
function PurchaseOrderReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#modal-common #id").val(Id);
        $("#modal-common #statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#modal-common .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/PurchaseOrder/PurchaseOrderApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#POListGrid').data('kendoGrid').dataSource.read();
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function InvoiceApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-commons").modal('show');
        $("#modal-commons #id").val(Id);
        $("#modal-commons #statusid").val(2)
        $("#modal-commons #lblReason").text("Approve Reason ")
        $("#modal-commons .modal-title").text("Approve Reason");
        return;
    }
    var statuscode = 2;
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $("#ItemDetail").modal('hide');
                $('#POListGrid').data('kendoGrid').dataSource.read();
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
                $('#BatchPOListGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function InvoiceRejectEdit(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-commons").modal('show');
        $("#modal-commons #id").val(Id);
        $("#modal-commons #statusCode").val(3)
        $("#modal-commons #lblReason").text("Reject Reason ")
        $("#modal-commons .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                PageReaload();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

$(document).on("click", "#btnDoneEdit", function (e) {
    var txtReason = $("#modal-commons #txtReason").val();
    var status = parseInt($("#modal-commons #statusCode").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    var Id = $("#modal-commons #id").val();
    var statuscode = 3;
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                /*PageReaload();*/
                toastr.success(res.Message, "Success");
                $("#txtReason").val("");
                InvoicePageReload(res.Data);
                //$("#modal-commons").modal('hide');
                /*location.reload(true);*/
                //var url = "Edit?purchaseOrderId=" + res.Data + "&isListlocation=Yes#parentHorizontalTab2";
                //$(location).attr('href', url);
                /*window.location.href = "Edit?purchaseOrderId=" + res.Data + "&isListlocation=Yes#parentHorizontalTab2";*/
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-commons").modal('hide');
});

function InvoiceApproveEdit(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }

    var statuscode = 2;
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { invidS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                PageReaload();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function InvoiceReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    //else {
    //    $("#modal-commons").modal('show');
    //    $("#id").val(Id);
    //    $('#ModalReason').text("Reject Reason");
    //    $('#statusid').val(3);

    //    return;
    //}
    else {
        $("#modal-commons").modal('show');
        $("#modal-commons #id").val(Id);
        $("#modal-commons #statusid").val(3)
        $("#modal-commons #lblReason").text("Reject Reason ")
        $("#modal-commons .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { invidS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#POListGrid').data('kendoGrid').dataSource.read();
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
                $('#BatchPOListGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

$(document).on("click", "#btnDone", function (e) {
    var txtReason = $("#modal-commons #txtReason").val();
    var status = parseInt($("#modal-commons #statusid").val());
    if (status == 3) {
        if (txtReason == "" || txtReason == undefined || txtReason == null) {
            toastr.info("Please enter reject reason.", "Validation");
            return false;
        }
    }
    //var Id = $("#modal-commons #id").val();
    //var txtReason = $("#modal-commons #txtReason").val();
    //var txtReason = $("#modal-commons #txtReason").val();
    //if (txtReason == "" || txtReason == undefined || txtReason == null) {
    //    toastr.info("Please enter reason.", "Validation");
    //    return false;
    //}
    var IdS = [];

    if ($("#id").val() != "" && $("#id").val() != null) {
        IdS.push($("#id").val());
    } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
        IdS = $("#idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }
    var _url = '/PurchaseOrder/InvoiceApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { invidS: Id, status: status, reason: txtReason },
        success: function (res) {
            if (res.Code == 200) {
                $("#ItemDetail").modal('hide');
                $('#POListGrid').data('kendoGrid').dataSource.read();
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
                $('#BatchPOListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#modal-commons #txtReason").val("");
                $("#modal-commons").modal('hide');
            } else if (res.Code == 300) {
                $("#ItemDetail").modal('hide');
                $('#POListGrid').data('kendoGrid').dataSource.read();
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
                $('#BatchPOListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#modal-commons #txtReason").val("");
                $("#modal-commons").modal('hide');
            } else if (res.Code == 424) {
                $("#ItemDetail").modal('hide');
                $('#POListGrid').data('kendoGrid').dataSource.read();
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
                $('#BatchPOListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
                $("#modal-commons #txtReason").val("");
                $("#modal-commons").modal('hide');
            }
            else {
                toastr.error(res.Message, "Error");
            }
            $('.checkAllList').prop('checked', false);

        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
    $("#modal-commons").modal('hide');
});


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
    var poIdS = [];

    if ($("#modal-common #id").val() != "" && $("#modal-common #id").val() != null) {
        poIdS.push($("#modal-common #id").val());
    } else if ($("#modal-common #idsList").val() != "" && $("#modal-common #idsList").val() != null) {
        poIdS = $("#modal-common #idsList").val().split(',');
    } else {
        toastr.error("Somthing went wrong.", "Error");
        return;
    }


    var statuscode = 3;
    var _url = '/PurchaseOrder/PurchaseOrderApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { poidS: poIdS, status: status, reason: txtReason },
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

function StatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/StatusFilters"
            }
        },
        optionLabel: "--Select--"
    });
}

function StatusFilterPOList(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function StatusFilterInv(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/StatusFilterInv"
            }
        },
        optionLabel: "--Select--"
    });
}

function SearchPOList() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#POListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function SearchPOOpenList() {
    if (document.getElementById('SerchTextPOOpenList').value != null && document.getElementById('SerchTextPOOpenList').value.trim() != '') {
        $("#POOpenListGrid").data("kendoGrid").dataSource.page(1);
    }
}


$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchPOList();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("POListGrid");
}

$("#SerchTextPOOpenList").keypress(function (event) {
    if (event.which == 13) {
        SearchPOOpenList();
        //SearchBatchPOList();
    }
});

function ClearSearchPOOpenList() {
    $("#SerchTextPOOpenList").val('');
    ClearAllFilters("POOpenListGrid");
}

$("#SerchTextBatchPOList").keypress(function (event) {
    if (event.which == 13) {
        SearchBatchPOList();
    }
});

function SearchBatchPOList() {
    if (document.getElementById('SerchTextBatchPOList').value != null && document.getElementById('SerchTextBatchPOList').value.trim() != '') {
        $("#BatchPOListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearchBatchPOList() {
    $("#SerchTextBatchPOList").val('');
    ClearAllFilters("BatchPOListGrid");
}

$("#SerchTextCloseList").keypress(function (event) {
    if (event.which == 13) {
        SearchCloseList();
    }
});

function SearchCloseList() {
    if (document.getElementById('SerchTextCloseList').value != null && document.getElementById('SerchTextCloseList').value.trim() != '') {
        $("#CloseListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearchCloseList() {
    $("#SerchTextCloseList").val('');
    ClearAllFilters("CloseListGrid");
}


function ManualuAchive(Id) {
    if (!confirm('Are you sure, you want to Archive ?')) {
        return;
    }
    var _url = '/PurchaseOrder/PurchaseOrderManualuAchive';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id },
        success: function (res) {
            if (res.Code == 200) {
                var grid = $('#POListGrid').data('kendoGrid');
                var dataItem = grid.dataSource.get(Id);

                if (dataItem) {
                    dataItem.set('Action', 'Archived');
                    grid.dataSource.sync();
                    toastr.success(res.Message, "Success");
                }
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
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

$(function () {
    $('[data-toggle="tooltip"]').tooltip()
})

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});


$(function () {
    $("body").delegate('#datetimepicker1, #datetimepicker2, #datetimepicker3', "focusin", function () {
        $(this).datetimepicker({
            format: 'MM/DD/YYYY'
        });
    });
});


$(document).on("click", "#tabPOList", function (e) {
    SetTimeOut("POListGrid");
});
$(document).on("click", "#tabPOOpen", function (e) {
    SetTimeOut("POOpenListGrid");
});
$(document).on("click", "#tabPOReadyToBatch", function (e) {
    SetTimeOut("BatchPOListGrid");
});
$(document).on("click", "#tabApprover", function (e) {
    SetTimeOut("SendToBillListGrid");
});
$(document).on("click", "#tabPOClosed", function (e) {
    SetTimeOut("CloseListGrid");
});

function SetTimeOut(gridName) {
    setTimeout(function () {
        kendo.resize($("#" + gridName));
    }, 200)
}

function GetCommentDetail(Id, PoNo, InvNo) {
    var _url = '/PurchaseOrder/GetCommentDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, poNo: PoNo, invNo: InvNo },
        success: function (result) {
            $("#CommentDetail").modal('show');
            $("#CommentDetail .modal-title").html("Invoice Comments");
            $("#CommentDetail .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function ShowComent(comment) {
    $("#Comment").modal('show');
    $("#Comment .modal-body #txtComment").html(comment);
}

$(document).on("submit", "#formAddComment", function (e) {
    AddCommentValidation();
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
                window.location.href = "/PurchaseOrder/Index?isListlocation=Yes";
                $("#Comment .modal-body #txtComment").text('');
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

function AddCommentValidation() {
    $("#formAddComment").validate({
        rules: {
            Comment: { required: true }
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

$(document).on("submit", "#formAddComments", function (e) {
    CommentValidation();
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
                //PageReaload();
                //$("btnPreview").click();
                var currentDate = new Date();

                // Format the date as "MM-dd-yyyy hh:mm tt"
                var formattedDate = ("0" + (currentDate.getMonth() + 1)).slice(-2) + "-" +
                    ("0" + currentDate.getDate()).slice(-2) + "-" +
                    currentDate.getFullYear() + " " +
                    ("0" + (currentDate.getHours() % 12 || 12)).slice(-2) + ":" +
                    ("0" + currentDate.getMinutes()).slice(-2) + " " +
                    (currentDate.getHours() >= 12 ? "PM" : "AM");
                var html = '<div class="d-flex justify-content-end mb-4"><div class="msg_cotainer_send"><span><b>You</b></span><br>' + $("#Comment").val() + '<br><span style="width: 100px;" class="msg_time_send"><b>' + formattedDate + '</b></span></div></div>'
                $("#Comment").val('');
                $(".msg_card_body").append(html);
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

function CommentValidation() {
    $("#formAddComments").validate({
        rules: {
            Comment: { required: true }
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

$(document).on("click", "#btnAddCmnt", function (e) {
    $("#Comment .modal-body #txtComment").text('');
    var InvoiceId = $("#hdnInvoiceId").val();
    $("#AddComment").modal('show');
    $("#AddComment .modal-body #InvoiceId").val(InvoiceId);
});

function AddComment(id) {
    var InvoiceId = id;
    $("#AddComment").modal('show');
    $("#AddComment .modal-body #InvoiceId").val(InvoiceId);
}

function UploadInvoice(id, PoAmount, Amount, invId, invNo, serviceDate, poRecurringTypeId) {
    if (invNo == "null") {
        invNo = "";
    }
    if (serviceDate == "null") {
        serviceDate = null;
    }
    if (Amount == "0")
        Amount = PoAmount;
    if (poRecurringTypeId == "2") {
        invId = "00000000-0000-0000-0000-000000000000";
        invNo = '';
    }

    var _url = '/PurchaseOrder/UploadInvoice';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: id, amount: Amount, invoiceId: invId, invoiceNo: invNo, serviceDate: serviceDate },
        success: function (result) {
            $("#UploadINV").modal('show');
            $("#UploadINV .modal-body").html(result);
            $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
                format: 'MM/DD/YYYY'
            });
            $("#UploadINV").css("z-index", 1051);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

$(document).on("submit", "#frmInvoice", function (e) {
    InvoiceValidation();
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
                window.location.href = "/PurchaseOrder/Index?isListlocation=Yes";
                $("#UploadINV").modal('hide');
                toastr.success(res.Message, "Success");
                $('#POListGrid').data('kendoGrid').dataSource.read();
                $('#POOpenListGrid').data('kendoGrid').dataSource.read();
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

function InvoiceValidation() {
    $("#frmInvoice").validate({
        rules: {
            InvoiceAmount: { required: true, min: 1 },
            InvoiceNo: { required: true },
            DocumentFile: { required: true }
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

    jQuery.validator.addClassRules('InvoiceAmount', {
        required: true
    });

    jQuery.validator.addClassRules('InvoiceNo', {
        required: true
    });

    jQuery.validator.addClassRules('DocumentFile', {
        required: true
    });
}

$(document).on("submit", "#frmInvoices", function (e) {
    InvoicseValidation();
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
                PageReaload();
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

function InvoicesValidation() {
    $("#frmInvoices").validate({
        rules: {
            InvoiceAmount: { required: true, min: 1 },
            InvoiceNo: { required: true },
            DocumentFile: { required: true }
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

    jQuery.validator.addClassRules('InvoiceAmount', {
        required: true
    });

    jQuery.validator.addClassRules('InvoiceNo', {
        required: true
    });

    jQuery.validator.addClassRules('DocumentFile', {
        required: true
    });
}

function PageReaload() {
    location.reload();
    $("#InvoiceDetailTab").trigger('click');
}

function InvoicePageReload(id) {
    location.href = "Edit?purchaseOrderId=" + id + "&isListlocation=Yes#parentHorizontalTab2";
    //window.location = "Edit?purchaseOrderId=" + id + "&isListlocation=Yes#parentHorizontalTab2";
    //location.reload();
}

function ReciptReload(id) {
    window.location = "Edit?purchaseOrderId=" + id + "&isListlocation=No#parentHorizontalTab3";
    location.reload();
}


function PrivewFileInvoice(id) {

    fileQueue = [];
    $('#divShowAttchFileNames').html('');
    $('#documentViewer').addClass('d-none');

    $("#BilledOutDetailTabs").html('');
    LoadInvTabsNew(id, $('.PoId').val());
}

function updateButtonState() {
    var hasValidSelection = $(".row-checkbox:checked").filter(function () {
        return $(this).data("approvedstatus") == 1;
    }).length > 0;

    if (hasValidSelection) {
        $("#btnApprove, #btnReject").removeClass("disabled");
    } else {
        $("#btnApprove, #btnReject").addClass("disabled");
    }
}

// "Select All" functionality
$(".checkAllRows").on("change", function () {
    var isChecked = $(this).is(":checked");
    $(".row-checkbox").each(function () {
        $(this).prop("checked", isChecked).trigger("change");
    });
});

// Row selection event
$(document).on("change", ".row-checkbox", function () {
    var row = $(this).closest("tr");
    if ($(this).is(":checked")) {
        row.addClass("selected-row");
    } else {
        row.removeClass("selected-row");
    }
    updateButtonState();
});

function LoadInvTabsNew(id, poid) {
    var _url = '/PurchaseOrder/GetInvoiceAllTabsData';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { Invid: id, PoId: poid },
        beforeSend: function () {
        },
        success: function (result) {
            $("#BilledOutDetailTabs").html('');
            $("#BilledOutDetailTabs").html(result);
            $("#BilledOutDetailTabs").removeClass("d-none");

            // PO
            var f = document.forms['formINVPOD'];
            for (var i = 0, fLen = f.length; i < fLen; i++) {
                f.elements[i].disabled = true;
            }
            // Invocie 
            var f = document.forms['formPOInvBOD'];
            for (var i = 0, fLen = f.length; i < fLen; i++) {
                f.elements[i].disabled = true;
            }

            // Tabs
            $('#parentHorizontalTabInv').easyResponsiveTabs({
                type: 'default', //Types: default, vertical, accordion
                width: 'auto', //auto or any width like 600px
                fit: true, // 100% fit in a container
                tabidentify: 'hor_2', // The tab groups identifier
                activate: function (event) { // Callback function if tab is switched
                    var $tab = $(this);
                    var $info = $('#nested-tabInfo');
                    var $name = $('span', $info);
                    $name.text($tab.text());
                    $info.show();
                }
            });
            GetPOInvoiceAttachements(id);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function PrivewFiles() {
    //$(".divInvoiceDetails").addClass("d-none");
    $(".divDocumentViewer").removeClass("d-none");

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
    if ($('#POInvoice_DocumentFile')[0].files[0] == undefined || $('#POInvoice_DocumentFile')[0].files[0] == '') {
        if ($(".fullPath").val() != undefined && $(".fullPath").val() != '') {
            $("#documentViewer").html('');
            $("#documentViewer").html(html);
            $("#documentViewer embed").attr('src', '');
            $("#documentViewer embed").attr('src', $(".fullPath").val() + "#navpanes=0");
            return;
        }
        $(".divInvoiceDetails").removeClass("d-none");
        $(".divDocumentViewer").addClass("d-none");
        toastr.error("Please Select File.", "Error");
        return;
    }
    var formData = new FormData();
    formData.append("files", $('#POInvoice_DocumentFile')[0].files[0]);
    var _url = '/PurchaseOrder/InvoiceView';
    $.ajax(
        {
            url: _url,
            data: formData,
            processData: false,
            contentType: false,
            type: "POST",
            success: function (data) {
                $("#documentViewer").html('');
                $("#documentViewer").html(html);
                $("#documentViewer embed").attr('src', '');
                $("#documentViewer embed").attr('src', '/images/PriviewInvoice.pdf');
            }
        }
    );
}

function ClosePrivewFiles() {
    //$(".divInvoiceDetails").removeClass("d-none");
    $("#embedJobsheet").attr('src', '');
    fileQueue = [];
    $('#divShowAttchFileNames').html('');
    $(".divDocumentViewer").addClass("d-none");

    $(".card-footer #InvoiceId").val('');
    LoadInvTabs('', $('.PoId').val());
    $("#InvoiceDetailTabInv").addClass('d-none');
    $("#PaymentInfoTab").addClass('d-none');
}


function GetPOInvoiceAttachements(id) {
    var _url = '/PurchaseOrder/GetPOInvoiceAttachements';
    $.ajax({
        url: _url,
        type: 'Get',
        data: { id: id },
        beforeSend: function () {
        },
        success: function (res) {
            if (res.Code == 200 && res.Data != null) {

                var html = "";
                for (let i = 0; i < res.Data.length; i++) {
                    html += `<div class="d-flex" style="padding:2px">
                          <h6 class="w-100 cursor-pointer attchfilename" onclick="updateEmbedSrc('${res.Data[i].AttachementUrl}')" >${res.Data[i].OriginalAttchementName}</h6>
                     </div>`;
                }
                $("#divShowAttchFileNames").removeClass('d-none');
                $("#divShowAttchFileNames").append(html);
                $('#divShowAttchFileNames h6:first').addClass('selected-item');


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
                if (res.Data.length > 0 && res.Data[0].AttachementUrl != undefined && res.Data[0].AttachementUrl != '') {
                    $("#documentViewer").html('');
                    $("#documentViewer").html(html);
                    $("#documentViewer embed").attr('src', '');
                    $("#documentViewer embed").attr('src', res.Data[0].AttachementUrl + "#navpanes=0");
                    $('.divNewAttachement').addClass("d-none");
                    //$(".divCloseViewBill").removeClass("col-md-3");
                    //$(".divCloseViewBill").addClass("col-md-10");
                    $('#documentViewer').removeClass('d-none');

                }
                else {
                    $('.divNewAttachement').removeClass("d-none");
                    //$(".divCloseViewBill").removeClass("col-md-10");
                    //$(".divCloseViewBill").addClass("col-md-3");

                    $("#documentViewer embed").attr('src', '');
                    $(".documentViewer").addClass("d-none");
                }
                $(".divDocumentViewer").removeClass("d-none");
            }
            var _url = '/PurchaseOrder/GetInvoiceComment';
            $.ajax({
                url: _url,
                type: 'POST',
                data: { id: id },
                success: function (result) {

                    $(".card-footer #InvoiceId").val(id);
                    $(".msg_card_body").html('');
                    $(".msg_card_body").html(result);
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        },
        error: function (jqXHR) {
        },
        complete: function () {
        }
    });
}

//$(document).on("change", "#newAttchements", function () {
//    ShowBillAttachement();
//});

//function ShowBillAttachement() {
//    const newAttch = $("#newAttchements")[0];
//    const files = newAttch.files;
//    var file = files[0];


//    var documentType = 'type="application/pdf"';
//    var isSafari = /^((?!chrome|android).)*safari/i.test(navigator.userAgent);

//    if (isSafari) {
//        documentType = '';
//    }

//    var html = '<div class="col-md-12">' +
//        '<div class="col-12" >' +
//        '<div class="row gutter-20">' +
//        '<embed id="embedJobsheet" src="" ' + documentType + ' frameBorder="0" scrolling="auto" style="height:750px;width:100%;"/>' +
//        '</div></div></div>'
//    $("#documentViewer").html('');
//    $("#documentViewer").html(html);

//    if (file && file.type === "application/pdf") {
//        var reader = new FileReader();

//        // When the file is read successfully, display it in the embed 
//        reader.onload = function (e) {
//            var embed = document.getElementById("embedJobsheet");
//            embed.src = e.target.result + "#toolbar=0"; // Use the data URL from FileReader
//        };

//        reader.readAsDataURL(file);
//    }

//    var html = "";
//    for (let i = 0; i < files.length; i++) {
//        html += `<div class="d-flex" style="padding:2px">
//                          <h6 class="w-100 cursor-pointer attchfilename" onclick="updateIframeSrcFromQueue(${i},this)" ">${files[i].name}</h6>
//                     </div>`;
//    }
//    $("#divShowAttchFileNames").removeClass('d-none');
//    $("#divShowAttchFileNames").append(html);
//    $('#divShowAttchFileNames h6:first').addClass('selected-item');
//}

function updateIframeSrcFromQueue(index, event) {
    var items = document.querySelectorAll('#divShowAttchFileNames h6');
    items.forEach(function (item) {
        item.classList.remove('selected-item');
    });

    $(event).closest('.attchfilename').addClass('selected-item');

    // Check if the file exists in the queue
    var file = fileQueue[index];
    if (file && file.type === "application/pdf") {
        var reader = new FileReader();

        reader.onload = function (e) {
            document.getElementById('embedJobsheet').src = e.target.result + "#toolbar=0";
        };

        reader.readAsDataURL(file);
    } else {
        console.error("The selected file is not a PDF.");
    }
}

function updateEmbedSrc(url) {
    // Set the iframe's src to the clicked item's URL
    var items = document.querySelectorAll('#divShowAttchFileNames h6');
    items.forEach(function (item) {
        item.classList.remove('selected-item');
    });

    // Add 'selected-item' class to the clicked item
    event.target.classList.add('selected-item');
    document.getElementById('embedJobsheet').src = url + "#toolbar=0"; // Add toolbar=0 to disable the PDF viewer toolbar
}

//function SaveBillAttchement() {
//    const newAttch = $("#newAttchements")[0];
//    const files = newAttch.files;

//    if (files.length === 0 ){
//        toastr.info("Please select at least one file.",'Validation');
//        return;
//    }

//    const allowedExtensions = ['pdf'];
//    let invalidFiles = [];
//    const formData = new FormData();

//    for (let i = 0; i < files.length; i++) {
//        const file = files[i];
//        const fileExtension = file.name.split('.').pop().toLowerCase();

//        if (!allowedExtensions.includes(fileExtension)) {
//            invalidFiles.push(file.name);
//        } else {
//            formData.append("files", file);
//        }
//    }

//    if (invalidFiles.length > 0) {
//        toastr.info(`Only PDF files are allowed.Invalid file(s) are: ${invalidFiles.join(', ')}. `,'Validation');
//        return;
//    }

//    formData.append("invoiceId", $("#InvoiceId").val())
//    $.ajax({
//        type: "POST",
//        processData: false,
//        contentType: false,
//        data: formData,
//        url: '/PurchaseOrder/SavePOInvoiceWithFiles',
//        success: function (res) {
//            if (res.Code == 200) {
//                toastr.success(res.Message, "Success");
//                $("#newAttchements").val("");
//                $(".divNewAttachement").addClass('d-none');
//                $(".divCloseViewBill").removeClass('col-md-3');
//                $(".divCloseViewBill").removeClass('col-md-10');

//                /*location.reload();*/
//            }
//            else {
//                toastr.error(res.Message, "Error");
//            }
//        },
//        error: function (e) {
//            toastr.error("Server get error response.", "Error");
//        }
//    });
//}

$(document).on("change", "#CustomerId", function (e) {
    var _url = '/PurchaseOrder/LeaseLocationDdl?customerId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#LeaseLocationId").empty();
                $("#LeaseLocationId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#LeaseLocationId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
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

// PO Transfer 
//function Transfer(id) {
//    var PurchaseOrderId = id;
//    $("#POTransfer").modal('show');
//    $("#POTransfer .modal-body #PurchaseOrderId").val(PurchaseOrderId);
//}

// PO Transfer 
function Transfer(Id) {
    var _url = '/PurchaseOrder/AddPOTransfer';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { purchaseOrderId: Id },
        success: function (result) {
            $("#POTransfer").modal('show');
            $("#POTransfer .modal-body").html(result);
            $('#DatePickerTransferDate').datetimepicker({
                useCurrent: false,
                format: 'MM/DD/YYYY'
            });
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function GetInvoiceDetail(Id) {
    var _url = '/PurchaseOrder/GetInvoiceDetail';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { invoiceId: Id },
        success: function (result) {
            $(".invoiceDetail").html('');
            $(".invoiceDetail").html(result);
            $('.invoiceDetail #datetimepicker1').datetimepicker({
                useCurrent: false,
                format: 'MM/DD/YYYY'
            });
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

$('#datetimepickerDueDate').datetimepicker({
    useCurrent: false,
    format: 'MM/DD/YYYY'
});
$('#datetimepickerPaymentDate').datetimepicker({
    useCurrent: false,
    format: 'MM/DD/YYYY'
});

//$('#DatePickerTransferDate').datetimepicker({
//    useCurrent: false,
//    format: 'MM/DD/YYYY'
//});


//Release
function Release(id) {
    var isFromPayable = $("#hdnIsFromPayable").val();
    window.location.href = "/PurchaseOrder/ReleasePurchaseOrder?purchaseOrderId=" + id + "&isFromPayable=" + isFromPayable;
}

$(document).on("submit", "#formAddTransfer", function (e) {
    AddTransferValidation();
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
                //window.location.href = "/PurchaseOrder/Index?isListLocation=Yes";
                window.location.href = "/PurchaseOrder/Index?isListlocation=Yes#parentHorizontalTab2";
                $("#Comment .modal-body #txtComment").text('');
                $("#POTransfer").modal('hide');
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

function AddTransferValidation() {
    $("#formAddTransfer").validate({
        rules: {
            TransferDate: { required: true },
            Empid: { required: true },
            EmployeeId: { required: true },
            BillingTypeId: { required: true },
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
    jQuery.validator.addClassRules("ProjectValidation", {
        required: true,
    });
}

// End PO Transfer

//function ReadParamTransport() {
//    var SearchText = document.getElementById('SearchText').value;
//    return {
//        SearchText: SearchText,
//        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
//    }
//}

//$(document).ready(function () {
//    $(".filter").click(function () {
//        $(this).toggleClass("active");
//    });
//});


//function SearchReleaseAndTransferLog() {
//    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
//        $("#ReleaseAndTransferLogGrid").data("kendoGrid").dataSource.page(1);
//    }
//}
//function ClearSearch() {
//    $("#SearchText").val('');
//    ClearAllFilters("ReleaseAndTransferLogGrid");
//}

//function ClearAllFilters(gridName) {
//    if ($("form.k-filter-menu button[type='reset']").length > 0) {
//        $("form.k-filter-menu button[type='reset']").trigger("click");
//    } else if (gridName != undefined && gridName != null && gridName != '') {
//        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
//            $("#" + gridName).data("kendoGrid").dataSource.page(1);
//        } else {
//            $("#" + gridName).data("kendoGrid").dataSource.read();
//        }
//    }
//}
var itemDetailsObj = [];
var itemDetailsTaxObj = [];



function ReadParamTransportArchivedPurchaseOrder() {
    var SearchText = document.getElementById('SearchTextPOArchived').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function DeleteArchivedPurchaseOrder(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/PurchaseOrder/DeleteArchivedPurchaseOrder?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#POArchivedListGrid').data('kendoGrid').dataSource.read();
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


$("#SearchTextPOArchived").keypress(function (event) {
    if (event.which == 13) {
        SearchPOArchived();
    }
});

function SearchPOArchived() {
    if (document.getElementById('SearchTextPOArchived').value != null && document.getElementById('SearchTextPOArchived').value.trim() != '') {
        $("#POArchivedListGrid").data("kendoGrid").dataSource.page(1);
    }
}
function ClearSearchPOArchived() {
    $("#SearchTextPOArchived").val('');
    ClearAllFilters("POArchivedListGrid");
}

/* PO Comments Start */

function POGetCommentDetail(Id, PoNo, InvNo) {
    var _url = '/PurchaseOrder/POGetCommentDetails';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id, poNo: PoNo, invNo: InvNo },
        success: function (result) {
            $("#CommentDetail").modal('show');
            $("#CommentDetail .modal-title").html("PO Comments");
            $("#CommentDetail .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

function POAddComment(id) {
    var poId = id;
    $("#POAddComment").modal('show');
    $("#POAddComment .modal-body #POId").val(poId);
}

$(document).on("submit", "#formAddPOComment", function (e) {
    AddPOCommentValidation();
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
                window.location.href = "/PurchaseOrder/Index?isListlocation=Yes";
                $("#Comment .modal-body #txtComment").text('');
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

function AddPOCommentValidation() {
    $("#formAddPOComment").validate({
        rules: {
            Comment: { required: true }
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

$(document).on("click", "#btnAddPOCmnt", function (e) {
    $("#Comment .modal-body #txtComment").text('');
    var POId = $("#hdnpocId").val();
    $("#POAddComment").modal('show');
    $("#POAddComment .modal-body #POId").val(POId);
});

/* PO Comments End */

/* Billed Out Inv Section Start*/

/// Builled Inv Sections ///

function LoadInvTabs(id, poid) {
    var _url = '/PurchaseOrder/GetInvoiceAllTabsData';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { Invid: id, PoId: poid },
        beforeSend: function () {
            $('#divLoading').show(); // Ensure loader is displayed
        },
        success: function (result) {
            $('#divLoading').show();

            $("#BilledOutDetailTabs").html('');
            $("#BilledOutDetailTabs").html(result);
            $("#BilledOutDetailTabs").removeClass("d-none");

            // PO
            var f = document.forms['formINVPOD'];
            for (var i = 0, fLen = f.length; i < fLen; i++) {
                f.elements[i].disabled = true;
            }
            // Invocie 
            var f = document.forms['formPOInvBOD'];
            for (var i = 0, fLen = f.length; i < fLen; i++) {
                f.elements[i].disabled = true;
            }

            // Tabs
            $('#parentHorizontalTabInv').easyResponsiveTabs({
                type: 'default', //Types: default, vertical, accordion
                width: 'auto', //auto or any width like 600px
                fit: true, // 100% fit in a container
                tabidentify: 'hor_2', // The tab groups identifier
                activate: function (event) { // Callback function if tab is switched
                    var $tab = $(this);
                    var $info = $('#nested-tabInfo');
                    var $name = $('span', $info);
                    $name.text($tab.text());
                    $info.show();
                }
            });

            $('#divLoading').hide();

            //AddServiceDate();
        },
        error: function (jqXHR) {
            $('#divLoading').hide();
        },
        complete: function (jqXHR, status) {
        }
    });
}


function AddServiceDate(that) {
    if ($(that).find('i').hasClass('expand')) {
        $(that).find('i').removeClass('expand');
        $(that).find('i').addClass('fa-angle-down');
        $(that).find('i').removeClass('fa-angle-right');
        $(that).find('i').addClass('collaps');
    }
    else {
        $(that).find('i').addClass('expand');
        $(that).find('i').removeClass('fa-angle-down');
        $(that).find('i').addClass('fa-angle-right');
        $(that).find('i').removeClass('collaps');
    }
    //var text = $(that).text();
    //if (text == 'Show Items')
    //    $(that).text('Hide Items');
    //else
    //    $(that).text('Show Items');
    /*$(that).closest('.ItemQtyDetailRow').toggle();*/
    var itemCodeId = $(that).closest('tr').find('.hdnItemCodeId').val();
    var TotalQty = parseInt($(that).closest('tr').find('.txtquantity').val());
    if (TotalQty == undefined || TotalQty < 0) {
        return;
    }
    child = $(that).closest('tr').next('tr.ItemQtyDetailRow');
    $(child).find('.tblPoItemQty tbody .newRow').remove();
    var ExistingItem = $(child).find('.tblPoItemQty tbody tr').length;

    var count = TotalQty - ExistingItem;

    if (TotalQty > ExistingItem) {
        var html = '';
        for (var i = 1; i < count + 1; i++) {
            var index = i + ExistingItem;
            html += '<tr class="newRow"><input type="hidden" value=' + itemCodeId + ' class="ItemCodeId"><td>' + index + '</td><td><div class="input-group datetimepickerReceivedDate" id="datetimepickerReceivedDate"><input type="text" class="form-control ServiceStartDate" name="ServiceStartDate" id="ServiceStartDate"><div class="input-group-prepend"><a href="javascript:" class="input-group-text"><i class="far fa-calendar-alt"></i></a></div></div></td>' +
                '<td><div class="input-group datetimepickerReceivedDate" id="datetimepickerReceivedDate"><input type="text" class="form-control ServiceEndDate" name="ServiceEndDate" id="ServiceEndDate"><div class="input-group-prepend"><a href="javascript:" class="input-group-text"><i class="far fa-calendar-alt"></i></a></div></div></td></tr>';
        }
        var child = $(that).closest('tr').next('tr.ItemQtyDetailRow');
        $(child).find('.tblPoItemQty tbody').append(html);
        $('.datetimepickerReceivedDate').datetimepicker({
            useCurrent: false,
            format: 'MM/DD/YYYY',
            widgetPositioning: {
                horizontal: 'auto',
                vertical: 'bottom'
            }
        });
    }

    $(that).closest('tr').next('tr.ItemQtyDetailRow').toggle();
}

/* Billed Out Inv Section End*/


function ArchivedPONumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/ArchivedPONumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ArchivedPOTypeListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/ArchivedPOTypeListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ArchivedPOActionListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/ArchivedPOActionListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ArchivedPOBillableListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/ArchivedPOBillableListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ArchivedPOVendorListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/ArchivedPOVendorListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ArchivedPORequestorListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/ArchivedPORequestorListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ArchivedPOLocationListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/ArchivedPOLocationListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


$(document).on("change", "#BranchLocationId", function (e) {

    if ($("#BranchLocationId").val() == '' || $("#BranchLocationId").val() == undefined) {
        $("#AsignedToIds").empty();
        // Refresh the Chosen plugin
        $("#AsignedToIds").trigger("chosen:updated");

        $("#BillingTypeId").empty();
        $("#BillingTypeId").append("<option value>-- Select --</option>");
        $("#CustomerId").empty();
        $("#CustomerId").append("<option value>-- Select --</option>");
        return;
    }

    var branchLocationId = $("#BranchLocationId").val();
    var _url = '/PurchaseOrder/GetBranchMappingData';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { branchLocationId: branchLocationId },
        success: function (response) {
            if (response.Code == 200) {
                $("#AsignedToIds").empty();
                if (response.Data.ListOfSupervisor.length > 0) {
                    for (var i = 0; i < response.Data.ListOfSupervisor.length; i++) {
                        $("#AsignedToIds").append("<option value='" + response.Data.ListOfSupervisor[i].Value + "'>" + response.Data.ListOfSupervisor[i].Text + "</option>");
                    }
                }
                // Refresh the Chosen plugin
                $("#AsignedToIds").trigger("chosen:updated");

                $("#BillingTypeId").empty();
                $("#BillingTypeId").append("<option value>-- Select --</option>");
                if (response.Data.ListOfBilingType.length > 0) {
                    for (var i = 0; i < response.Data.ListOfBilingType.length; i++) {
                        $("#BillingTypeId").append("<option value='" + response.Data.ListOfBilingType[i].Value + "'>" + response.Data.ListOfBilingType[i].Text + "</option>");
                    }
                }

                $("#CustomerId").empty();
                $("#CustomerId").append("<option value>-- Select --</option>");
                if (response.Data.ListOfCustomer.length > 0) {
                    for (var i = 0; i < response.Data.ListOfCustomer.length; i++) {
                        $("#CustomerId").append("<option value='" + response.Data.ListOfCustomer[i].Value + "'>" + response.Data.ListOfCustomer[i].Text + "</option>");
                    }
                }

            } else {
                //toastr.error("Error while get AFE Number data", "error");
            }
        },
        error: function () {

        }
    });

});

function SavePOClosedListGrid(e) {
    var grid = e.sender;

    setTimeout(function () {
        var resizedColumn = e.column;
        var newWidth = e.newWidth;

        var columnList = [];
        var allColumns = [];

        // Add resized column (if any)
        if (resizedColumn) {
            columnList.push({
                ColumnName: resizedColumn.field,
                DisplayName: resizedColumn.title,
                IsVisible: true,
                ColumnWidth: newWidth || resizedColumn.width
            });
        }

        // Add all columns to allColumns array
        grid.columns.forEach(function (col) {
            let colData = {
                ColumnName: col.field,
                DisplayName: col.title,
                IsVisible: col.hidden ? false : true,
                ColumnWidth: parseInt(col.width) || 100
            };
            allColumns.push(colData);
        });

        // Get updated sort info
        var sortInfo = grid.dataSource.sort();
        var sortColumn = null;
        var sortDir = null;

        if (sortInfo && sortInfo.length > 0) {
            sortColumn = sortInfo[0].field;
            sortDir = sortInfo[0].dir;

            // 🔁 Add sorted column to columnList if it's not already there
            var alreadyExists = columnList.some(c => c.ColumnName === sortColumn);
            if (!alreadyExists) {
                var sortedCol = grid.columns.find(c => c.field === sortColumn);
                if (sortedCol) {
                    columnList.push({
                        ColumnName: sortedCol.field,
                        DisplayName: sortedCol.title,
                        IsVisible: sortedCol.hidden ? false : true,
                        ColumnWidth: parseInt(sortedCol.width) || 100
                    });
                }
            }
        }

        var gridName = "POClosedList";
      

        $.ajax({
            url: '/Common/SaveGridColumnWidth',
            type: "POST",
            data: {
                columnList: columnList,
                allColumns: allColumns,
                gridName: gridName,
                sortColumn: sortColumn,
                sortDirection: sortDir
            },
            success: function (response) {
                if (response.Code == 200) {
                 //   toastr.success("Grid changes saved successfully.", "Success");
                } else {
                    toastr.error("Internal Server Error", "Error");
                }
            },
            error: function () {
                toastr.error("Internal Server Error", "Error");
            }
        });
    }, 100); // Allow Kendo to finish sorting first
}
