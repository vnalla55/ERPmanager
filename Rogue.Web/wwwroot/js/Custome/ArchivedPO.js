
$(document).ready(function () {

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#POArchivedListGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

    $("#columnamePOArchivedList").selectpicker({
        liveSearch: true
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    POArchivedGridLoadHideColumn('POArchivedList', 'POArchivedListGrid');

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
    $(".bs-searchbox").hide();
    $("#SearchTextPOArchived").keypress(function (event) {
        if (event.which == 13) {
            SearchPOArchived();
        }
    });



});


function ReadParamTransportArchivedPurchaseOrder() {
    var SearchText = document.getElementById('SearchTextPOArchived').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchPOArchived() {
    if (document.getElementById('SearchTextPOArchived').value != null && document.getElementById('SearchTextPOArchived').value.trim() != '') {
        $("#POArchivedListGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearSearchPOArchived() {
    $("#SearchTextPOArchived").val('');
    ClearAllFilters("POArchivedListGrid");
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


function POArchivedGridLoadHideColumn(gridName, kendoGridName) {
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

                var grid = $("#POArchivedListGrid").data("kendoGrid");
                var newOrder = response.Data;
                newOrder.unshift({ ColumnName: 'Select' });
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

function POArchivedListGridSaveColumn() {
    var grid = $("#POArchivedListGrid").data("kendoGrid");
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
        var _url = '/PurchaseOrder/SavePOArchivedListGridColumnDynamic';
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
        toastr.success("Grid Column save sucessfully.", "Success");
        location.reload();
    }
}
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
function AllDelete() {
    var idSArr = [];
    var grid = $("#POArchivedListGrid").data("kendoGrid");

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
                url: '/PurchaseOrder/AllDeleteArchivedPurchaseOrder',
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
        toastr.info("Please select at least one Item Class.", "Validation");
    }
}
function CommonGridRefresh() {
    $('#POArchivedListGrid').data('kendoGrid').dataSource.read();
}
