
$(document).ready(function () {

    // SuperAdmin Reason In Reject
    $(document).on("click", "#btnOk", function (e) {
        var IsCustomer = $("#IsCustomer").val();
        var txtReason = $('#modal-common #txtReason').val();
        var changeOrderInvoiceType = $("#ChangeOrderInvoiceType").val();
        var status = parseInt($("#statusCode").val());
        if (status == 3) {
            if (txtReason == "" || txtReason == undefined || txtReason == null) {
                toastr.info("Please enter reject reason.", "Validation");
                return false;
            }
        }

        if (IsCustomer == "true") {
            var Id = $("#id").val();
            $.ajax({
                url: '/ChangeOrderRequest/CustomerApproveReject',
                type: 'POST',
                dataType: 'json',
                data: { id: Id, status: status, reason: txtReason, changeOrderInvoiceType: changeOrderInvoiceType },
                success: function (res) {
                    if (res.Code == 200) {
                        $('#ChangeOrderRequestGrid').data('kendoGrid').dataSource.read();
                        toastr.success(res.Message, "Success");
                        $("#txtReason").val("");
                        $("#ChangeOrderInvoiceType").val(1);
                        $("#modal-common").modal('hide');
                        $("#modal-common-ChangeOrder").modal('hide');
                    }
                    else if (res.Code == 403) {
                        toastr.info(res.Message, "Info");
                        $("#txtReason").val("");
                        $("#ChangeOrderInvoiceType").val(1);
                        $("#modal-common").modal('hide');
                        $("#modal-common-ChangeOrder").modal('hide');
                    }
                    else {
                        toastr.error(res.Message, "Error");
                        $("#txtReason").val("");
                    }
                }, or: function (err) {
                    toastr.error(err, "Error");
                }
            });

        }
        else {
            var coIdS = [];

            if ($("#id").val() != "" && $("#id").val() != null) {
                coIdS.push($("#id").val());
            } else if ($("#idsList").val() != "" && $("#idsList").val() != null) {
                coIdS = $("#idsList").val().split(',');
            } else {
                toastr.error("Somthing went wrong.", "Error");
                return;
            }

            $.ajax({
                url: '/ChangeOrderRequest/ChangeOrderRequestApproveReject',
                type: 'POST',
                dataType: 'json',
                data: { coidS: coIdS, status: status, reason: txtReason, changeOrderInvoiceType: changeOrderInvoiceType },
                success: function (res) {
                    if (res.Code == 200) {
                        CommonGridRefresh();
                        toastr.success(res.Message, "Success");
                        ClearCommonModal();
                        $("#modal-common-ChangeOrder").modal('hide');
                    } else if (res.Code == 300) {
                        CommonGridRefresh();
                        toastr.info(res.Message, "Info");
                        ClearCommonModal();
                    } else if (res.Code == 424) {
                        CommonGridRefresh();
                        toastr.error(res.Message, "Error");
                        ClearCommonModal();
                    }
                    else if (res.Code == 403) {
                        toastr.info(res.Message, "Info");
                        ClearCommonModal();
                        $("#modal-common-ChangeOrder").modal('hide');
                    }
                    else {
                        toastr.error(res.Message, "Error");
                        ClearCommonModal();
                        $("#modal-common-ChangeOrder").modal('hide');

                    }
                    $('.checkAllJTList').prop('checked', false);
                }, or: function (err) {
                    toastr.error(err, "Error");
                }
            });
        }
       
        $("#modal-common").modal('hide');
        $("#modal-common-ChangeOrder").modal('hide');
    })

    $("#SearchText").keypress(function (event) {
        if (event.which == 13) {
            SearchChangeOrderRequests();
        }
    });

    $(document).on("submit", "#formQuotePdf", function (e) {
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
                    window.location.href = "/ChangeOrderRequest/Index";
                    //toastr.success(res.Message, "Success");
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

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columname", function (e) {
        var grid = $("#ChangeOrderRequestGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Change Order Name", ColumnName)) {
            grid.showColumn("ChangeOrderName");
        }
        else {
            grid.hideColumn("ChangeOrderName");
        }
        if (findValueInArray("Project Name", ColumnName)) {
            grid.showColumn("ProjectName");
        }
        else {
            grid.hideColumn("ProjectName");
        }
        if (findValueInArray("Customer", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Total Quote ($)", ColumnName)) {
            grid.showColumn("TotalQuote");
        }
        else {
            grid.hideColumn("TotalQuote");
        }
        if (findValueInArray("Total Cost ($)", ColumnName)) {
            grid.showColumn("TotalCost");
        }
        else {
            grid.hideColumn("TotalCost");
        }
        if (findValueInArray("Created Date", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Project Type", ColumnName)) {
            grid.showColumn("ProjectType");
        }
        else {
            grid.hideColumn("ProjectType");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Invoice Billing Type", ColumnName)) {
            grid.showColumn("InvoiceType");
        }
        else {
            grid.hideColumn("InvoiceType");
        }
        if (findValueInArray("Contact name", ColumnName)) {
            grid.showColumn("ContactPersonName");
        }
        else {
            grid.hideColumn("ContactPersonName");
        }
        if (findValueInArray("Customer Received Date", ColumnName)) {
            grid.showColumn("CustomerReceivedDate");
        }
        else {
            grid.hideColumn("CustomerReceivedDate");
        }
        if (findValueInArray("Customer Approval", ColumnName)) {
            grid.showColumn("CustomerApprovedStatus");
        }
        else {
            grid.hideColumn("CustomerApprovedStatus");
        }
    });
    gridLoadHideColumn();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#ChangeOrderRequestGrid').data('kendoGrid');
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
    var grid = $("#ChangeOrderRequestGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        idSArr.push(dataItem.id);
    });

    if (idSArr.length > 0) {

        var statusText = "";
        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $("#modal-common-ChangeOrder").modal('show');
                $("#idsList").val(idSArr);
                $("#statusCode").val(2);
                $("#IsCustomer").val(false);
                $("#modal-common-ChangeOrder .modal-title").text("Invoice Type");
                //$.ajax({
                //    type: "POST",
                //    url: '/ChangeOrderRequest/ChangeOrderRequestApproveReject',
                //    data: { coidS: idSArr, status: status },
                //    dataType: "json",
                //    success: function (res) {
                //        if (res.Code == 200) {
                //            CommonGridRefresh();
                //            toastr.success(res.Message, "Success");

                //        } else if (res.Code == 300) {
                //            CommonGridRefresh();
                //            toastr.info(res.Message, "Info");

                //        } else if (res.Code == 424) {
                //            CommonGridRefresh();
                //            toastr.error(res.Message, "Error");
                //        }
                //        else {
                //            toastr.error(res.Msg, "Error");
                //        }
                //        $('.checkAllJTList').prop('checked', false);

                //    },
                //    error: function () {
                //        /*toastr.error("Error while inserting data", "Error");*/
                //    }
                //});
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
        toastr.info("Please select at least one Change Order.", "Validation");
    }
}
function ReadChangeOrderRequest() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchChangeOrderRequests() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ChangeOrderRequestGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ClearChangeOrderRequests() {
    $("#SearchText").val('');
    ClearAllFilters("ChangeOrderRequestGrid");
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

// SuperAdmin only Grid approve /reject

function ChangeOrderRequestApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-common-ChangeOrder").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#IsCustomer").val(false);
        $("#modal-common-ChangeOrder .modal-title").text("Invoice Type");
        return;
    }
    var statuscode = 2;
    var _url = '/ChangeOrderRequest/ChangeOrderRequestApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { coidS: Id, status: statuscode },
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

function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
    $("#ChangeOrderInvoiceType").val(1);
}

function CommonGridRefresh() {
    $('#ChangeOrderRequestGrid').data('kendoGrid').dataSource.read();
}

function ChangeOrderRequestReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#id").val(Id);
        $("#statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#IsCustomer").val(false);
        $("#modal-common .modal-title").text("Reject Reason");
        return;
    }
    var statuscode = 3;
    var _url = '/ChangeOrderRequest/ChangeOrderRequestApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#ChangeOrderRequestGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function CustomerApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#IsCustomer").val(true);
        $("#id").val(Id);
        $("#statusCode").val(2);
        $("#modal-common #lblReason").text("Approve Reason ")
        $("#modal-common .modal-title").text("Approve Reason");
        return;
    }
    var _url = '/ChangeOrderRequest/CustomerApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#ChangeOrderRequestGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

function CustomerReject(Id) {
    if (!confirm('Are you sure, you want to Reject ?')) {
        return;
    }
    else {
        $("#modal-common").modal('show');
        $("#IsCustomer").val(true);
        $("#id").val(Id);
        $("#statusCode").val(3)
        $("#lblReason").text("Reject Reason ")
        $("#modal-common .modal-title").text("Reject Reason");
        return;
    }
    var _url = '/ChangeOrderRequest/CustomerApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                toastr.success(res.Message, "Success");
                $('#ChangeOrderRequestGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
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
                read: "/Project/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function ApprovedStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/JobTicket/JobTicketStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}



function ProjectTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Project/ProjectTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function ChangeOrderNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ChangeOrderRequest/ChangeOrderNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ChangeOrderProjectNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ChangeOrderRequest/ChangeOrderProjectNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ChangeOrderCustomerNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ChangeOrderRequest/ChangeOrderCustomerNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function ChangeOrderContactNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ChangeOrderRequest/ChangeOrderContactNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function InvoiceTypeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/Project/InvoiceTypeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function gridLoadHideColumn() {
    var _url = '/ChangeOrderRequest/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#ChangeOrderRequestGrid").data("kendoGrid");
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

                var grid = $("#ChangeOrderRequestGrid").data("kendoGrid");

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


function gridSaveColumn() {

    var grid = $("#ChangeOrderRequestGrid").data("kendoGrid");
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
        var _url = '/ChangeOrderRequest/SaveGridColumnDynamic';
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

function ExportCOAllPages() {
    var request = GetGridDataSourceRequest("ChangeOrderRequestGrid");
    var dataSource = $("#ChangeOrderRequestGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ChangeOrderRequest/ExportProjectsAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}