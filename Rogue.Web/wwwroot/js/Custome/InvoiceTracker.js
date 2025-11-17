function CustomerForemanFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/CustomerForemanFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
$(document).ready(function () {


    $("#export").click(function () {
        var str = escape(toCSV("InvoiceTrackerGrid"));
        var uri = 'data:text/csv;charset=utf-8,' + str;
        var downloadLink = document.createElement("a");
        downloadLink.href = uri;
        downloadLink.download = "InvoiceTracker.csv";

        document.body.appendChild(downloadLink);
        downloadLink.click();
        document.body.removeChild(downloadLink);

        //window.open("data:text/csv;charset=utf-8," + escape(toCSV("InvoiceTrackerGrid")));

        ///// Excel Export Code
        //var grid = $("#InvoiceTrackerGrid").data("kendoGrid");
        //grid.saveAsExcel();



    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(document).on("change", "#columnameInvoiceTracker", function (e) {
        var grid = $("#InvoiceTrackerGrid").data("kendoGrid");
        var ColumnName = $("#columnameInvoiceTracker").val();
        if (findValueInArray("Invoice #", ColumnName)) {
            grid.showColumn("InvoiceNo");
        }
        else {
            grid.hideColumn("InvoiceNo");
        }
        if (findValueInArray("Invoice Date", ColumnName)) {
            grid.showColumn("InvoiceDate");
        }
        else {
            grid.hideColumn("InvoiceDate");
        }
        if (findValueInArray("JobTicket #", ColumnName)) {
            grid.showColumn("JobTicketNo");
        }
        else {
            grid.hideColumn("JobTicketNo");
        }
        if (findValueInArray("Created Date", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Customer Name", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Total Amount ($)", ColumnName)) {
            grid.showColumn("Total");
        }
        else {
            grid.hideColumn("Total");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatusText");
        }
        else {
            grid.hideColumn("ApprovedStatusText");
        }
        if (findValueInArray("Payment Status", ColumnName)) {
            grid.showColumn("PaymentStatusText");
        }
        else {
            grid.hideColumn("PaymentStatusText");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
    });
    gridLoadHideColumnInvoiceTracker();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllInvList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#InvoiceTrackerGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
});

// Fallback for PrintFileName
function fetchPrintFilePdf(jobTicketId, invoiceNo) {
    $.ajax({
        url: '/JobTicket/GenerateInvoicePdf',
        type: 'POST',
        data: { id: jobTicketId },
        success: function (response) {
            if (response && response.PrintFileName) {
                $('#InvoiceTrackerGrid').data('kendoGrid').dataSource.read();
                /*window.open(response.PrintFileName, '_blank');*/
                OpenFileNewTab(response.PrintFileName, invoiceNo);
            } else {
                toastr.error("Failed to generate PDF for PrintFileName.", "Error");
            }
        },
        error: function () {
            toastr.error("An error occurred while generating the PrintFileName PDF.", "Error");
        }
    });
}

function POListBilledListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/PurchaseOrder/POListBilledListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

// Fallback for PrintWithTicketFileName
function fetchPrintWithTicketPdf(jobTicketId, invoiceNo) {
    $.ajax({
        url: '/JobTicket/GenerateInvoicePdf',
        type: 'POST',
        data: { id: jobTicketId },
        success: function (response) {
            if (response && response.PrintWithTicketFileName) {
                $('#InvoiceTrackerGrid').data('kendoGrid').dataSource.read();
                /*window.open(response.PrintWithTicketFileName, '_blank');*/
                OpenFileNewTab(response.PrintWithTicketFileName, invoiceNo);
            } else {
                toastr.error("Failed to generate PDF for PrintWithTicketFileName.", "Error");
            }
        },
        error: function () {
            toastr.error("An error occurred while generating the PrintWithTicketFileName PDF.", "Error");
        }
    });
}

function OpenFileNewTab(path, invoiceNo) {
    var _url = "/JobTicket/GetPdfFile?filePath=" + encodeURIComponent(path) + "&invoiceNo=" + invoiceNo;
    window.open(_url, '_blank');
}

function GetPaymentDetail(Id) {
    var _url = '/JobTicket/GetInvoicePaymentList?id=' + Id;
    $.ajax({
        url: _url,
        type: 'POST',
        data: { id: Id },
        success: function (result) {
            $("#ItemDetails").modal('show');
            $("#ItemDetails .modal-title").html("Payment Information");
            $("#ItemDetails .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}

var toCSV = function (gridId, ignoredTemplates) {

    var csv = '';

    // Get access to basic grid data
    var grid = $("#" + gridId).data("kendoGrid"),
        datasource = grid.dataSource,
        originalPageSize = datasource.pageSize();

    // Increase page size to cover all the data and get a reference to that data
    datasource.pageSize(datasource.total());
    var data = datasource.view();

    //add the header row
    for (var i = 0; i < grid.columns.length; i++) {
        var title = grid.columns[i].title,
            field = grid.columns[i].field;
        if (typeof (field) === "undefined") { continue; /* no data! */ }
        if (typeof (title) === "undefined") { title = field }

        title = title.replace(/"/g, '""');
        csv += '"' + title + '"';
        if (i < grid.columns.length - 1) {
            csv += ",";
        }
    }
    csv += "\n";

    // Add each row of data
    $.each(data, function (index, row) {
        // Do a first pass to parse any dates (may eventually need to parse other types of received values here)
        for (var i = 0; i < grid.columns.length; i++) {
            var fieldName = grid.columns[i].field;
            if (typeof (fieldName) === "undefined") { continue; }
            if (typeof row[fieldName] == "string" && row[fieldName].lastIndexOf("/Date(", 0) === 0) {
                row[fieldName] = kendo.parseDate(row[fieldName]);
            }
        }

        // Now generate the actual values
        for (var i = 0; i < grid.columns.length; i++) {
            var fieldName = grid.columns[i].field;
            if (typeof (fieldName) === "undefined") { continue; }

            // Get the template and use it to get the display value
            var tmpl = grid._cellTmpl(grid.columns[i], {});
            var kt = kendo.template(tmpl);
            value = kt(row);

            // Strip any HTML (needs to be inclosed in an outer tag to work)
            // Also strip any elements with the 'no-export' class
            // Also remove any label elements since they get used often in links
            var html = $('<div>' + value + '</div>');
            html.find('.label').remove();
            html.find('.no-export').remove();
            value = html.text().trim();

            // Format for CSV (escape quotes and add the comma)
            value = value.replace(/"/g, '""');
            csv += '"' + value + '"';
            if (i < grid.columns.length - 1) {
                csv += ",";
            }
        }
        csv += "\n";
    });
    // Reset datasource
    datasource.pageSize(originalPageSize);
    return csv;
};

function gridLoadHideColumnInvoiceTracker() {
    var _url = '/JobTicket/GetGridColumnDynamicInvoiceTracker';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#InvoiceTrackerGrid").data("kendoGrid");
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
                var grid = $("#InvoiceTrackerGrid").data("kendoGrid");

                if (grid != undefined) {
                    for (var i = 0; i < newOrder.length; i++) {
                        var field = newOrder[i];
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


function gridSaveColumnInvoiceTracker() {

    var grid = $("#InvoiceTrackerGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'InvoiceId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'InvoiceId') {
    //            arr.push(data);
    //        }
    //        //arr.push(data);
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

    //var columnList = JSON.stringify(columnsLists);

    if (arr.length > 0) {
        var _url = '/JobTicket/SaveGridColumnDynamicInvoiceTracker';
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
$("#columnameInvoiceTracker").selectpicker({
    liveSearch: true
});

function findValueInArray(value, arr) {
    for (var i = 0; i < arr.length; i++) {
        var name = arr[i];
        if (name == value) {
            return true;
        }
    }
    return false;
}

function InvoiceNumberListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/InvoiceNumberListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function InvoiceCustomerNameListFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/JobTicket/InvoiceCustomerNameListFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

//Super Admin All Checked JT Approve / Reject 
function AllInvApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#InvoiceTrackerGrid").data("kendoGrid");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var approvedStatus = $(this).attr("data-approvedstatus");
        if (approvedStatus == "1") {
            var dataItem = grid.dataItem(row);
            idSArr.push(dataItem.id);
        }
    });

    if (idSArr.length > 0) {

        if (status == "2") {
            if (!confirm('Are you sure, you want to Approve ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/JobTicket/InvoiceChangeApprovedStatus',
                    data: { invIdS: idSArr, approvedStatus: status },
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            InvCommonGridRefresh();
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            InvCommonGridRefresh();
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            InvCommonGridRefresh();
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            toastr.error(res.Msg, "Error");
                        }
                        $('.checkAllInvList').prop('checked', false);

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
                $("#statusCode").val(3);
                $("#IsInvoice").val('True');
                $("#lblReason").text("Reject Reason ");
                $("#modal-common .modal-title").text("Reject Reason");
                return;
            }
        }
    }
    else {
        toastr.info("Please select at least one Invoice  when the status is pending.", "Validation");
    }
}


// SuperAdmin only Grid approve /reject
function InvApproveOrReject(JobTicketId, status) {
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/JobTicket/InvoiceChangeApprovedStatus',
                data: { invIdS: JobTicketId, approvedStatus: status },
                dataType: "json",
                success: function (res) {
                    if (res.Code == 200) {
                        InvCommonGridRefresh();
                        toastr.success(res.Message, "Success");

                    } else if (res.Code == 300) {
                        InvCommonGridRefresh();
                        toastr.info(res.Message, "Info");

                    } else if (res.Code == 424) {
                        InvCommonGridRefresh();
                        toastr.error(res.Message, "Error");
                    } else {
                        toastr.error(res.Message, "Error");
                    }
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
            $("#id").val(JobTicketId);
            $("#statusCode").val(3);
            $("#IsInvoice").val('True');
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

function InvClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#IsInvoice").val('');
    $("#idsList").val('');
}

function InvCommonGridRefresh() {
    $('#InvoiceTrackerGrid').data('kendoGrid').dataSource.read();
}


function ExportInvoiceTracker() {
    var grid = $("#InvoiceTrackerGrid").data("kendoGrid");

    // Store the initial hidden state of each column
    var hiddenColumns = [];

    //Unhide all hidden columns before export
    grid.columns.forEach(function (column, index) {
        if (column.hidden) {
            hiddenColumns.push(index);
            grid.showColumn(index);
        }
    });

    grid.saveAsExcel();



    //window.location.reload();

    //gridLoadHideColumnInvoiceTracker();

    //// Restore the hidden state of the columns after export
    hiddenColumns.forEach(function (index) {
        grid.hideColumn(index); // Re-hide the column
    });

}

function ExportInvoiceTrackerListHeader(e) {

    var sheet = e.workbook.sheets[0];

    // Adjust date format for any date fields
    for (var rowIndex = 1; rowIndex < sheet.rows.length; rowIndex++) {
        var row = sheet.rows[rowIndex];
        /* if (row.type != "header") {*/
        for (var cellIndex = 0; cellIndex < row.cells.length; cellIndex++) {
            if (row.cells[cellIndex].value instanceof Date) {
                var date = new Date(row.cells[cellIndex].value);
                var options = {
                    year: 'numeric',
                    month: '2-digit',
                    day: '2-digit'
                };
                var dateExcel = date.toLocaleString('en-US', options);
                dateExcel = dateExcel.replace(',', ''); // Remove the comma from the formatted date
                row.cells[cellIndex].value = dateExcel;
            }
        }
        /*}*/
    }

    // Set auto width for all columns
    for (var i = 0; i < sheet.columns.length; i++) {
        sheet.columns[i].width = 120; //default iwdth
    }

    // List of column indices to remove
    var columnsToRemove = [0, 16]; // Indices of columns to remove 

    //// Remove specified columns and their corresponding cells
    columnsToRemove.sort((a, b) => b - a); // Sort indices in descending order to avoid index shifting
    columnsToRemove.forEach(function (colIndex) {
        // Remove column definition
        if (sheet.columns.length > colIndex) {
            sheet.columns.splice(colIndex, 1);
        }

        // Remove cells from each row
        sheet.rows.forEach(function (row) {
            if (row.cells.length > colIndex) {
                row.cells.splice(colIndex, 1); // Remove cell at the specified index
            }
        });
    });

}
function AllDelete() {
    var idSArr = [];
    var grid = $("#InvoiceTrackerGrid").data("kendoGrid");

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
                    url: '/JobTicket/AllDelete',
                    data: { ids: idSArr},
                    dataType: "json",
                    success: function (res) {
                        if (res.Code == 200) {
                            InvCommonGridRefresh();
                            toastr.success(res.Message, "Success");

                        } else if (res.Code == 300) {
                            InvCommonGridRefresh();
                            toastr.info(res.Message, "Info");

                        } else if (res.Code == 424) {
                            InvCommonGridRefresh();
                            toastr.error(res.Message, "Error");
                        }
                        else {
                            InvCommonGridRefresh();
                            toastr.error(res.Message, "Error");
                        }
                        $('.checkAllInvList').prop('checked', false);

                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
       
    }
    else {
        toastr.info("Please select at least one Invoice.", "Validation");
    }
}