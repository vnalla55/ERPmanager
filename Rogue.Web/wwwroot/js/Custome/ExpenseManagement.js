function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {

    $("#PayeeId").select2();

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    $(document).on("change", "#columname", function (e) {
        var grid = $("#ExpenseListGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Employee Name", ColumnName)) {
            grid.showColumn("CreatedByName");
        }
        else {
            grid.hideColumn("CreatedByName");
        }
        if (findValueInArray("GL Type", ColumnName)) {
            grid.showColumn("ExpenseTypeName");
        }
        else {
            grid.hideColumn("ExpenseTypeName");
        }
        if (findValueInArray("Reason", ColumnName)) {
            grid.showColumn("Reason");
        }
        else {
            grid.hideColumn("Reason");
        }
        if (findValueInArray("Amount ($)", ColumnName)) {
            grid.showColumn("Amount");
        }
        else {
            grid.hideColumn("Amount");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Expense Receipt", ColumnName)) {
            grid.showColumn("ExpenseId");
        }
        else {
            grid.hideColumn("ExpenseId");
        }
    });

    gridLoadHideColumn();

    // Super Admin All Checkbox Checked/Unchecked
    ////$(".checkAllJTList").on("click", function () {
    ////    var ele = this;
    ////    var state = $(ele).is(':checked');
    ////    var grid = $('#ExpenseListGrid').data('kendoGrid');
    ////    if (state == true) {
    ////        $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
    ////    }
    ////    else {
    ////        $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
    ////    }
    ////});
});

//Super Admin All Checked JT Approve / Reject 
function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#ExpenseListGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        if (dataItem.ApprovedStatus == 1) {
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
                    url: '/ExpenseManagement/ExpenseApproveReject',
                    data: { expIdS: idSArr, status: status },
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
        toastr.info("Please select at least one pending expense status.", "Validation");
    }
}


//function gridLoadHideColumn() {
//    var _url = '/ExpenseManagement/GetGridColumnDynamic';
//    $.ajax({
//        url: _url,
//        type: "Get",
//        dataType: "json",
//        traditional: true,
//        contentType: "application/json; charset=utf-8",
//        success: function (response, Status, xhr) {
//            if (response.Code == 200 && response.Data != null) {
//                response.Data.forEach(function (item) {
//                    var grid = $("#ExpenseListGrid").data("kendoGrid");
//                    if (grid != undefined) {
//                        var ColumnName = item.ColumnName;
//                        if (item.IsVisible) {
//                            grid.showColumn(ColumnName);
//                        } else {
//                            grid.hideColumn(ColumnName);
//                        }
//                    }
//                });
//                var newOrder = response.Data;
//                var grid = $("#ExpenseListGrid").data("kendoGrid");

//                for (var i = 0; i < newOrder.length; i++) {
//                    var field = newOrder[i];
//                    if (grid != undefined) {
//                        $(grid.columns).each(function () {
//                            if (this.field === field.ColumnName) {
//                                grid.reorderColumn(i, this);
//                            }
//                        });
//                    }
//                }
//            }
//        },
//        error: function () {
//        }
//    });
//}
function gridLoadHideColumn() {
    var _url = '/ExpenseManagement/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                var grid = $("#ExpenseListGrid").data("kendoGrid");

                if (grid != undefined) {
                    // Exclude the selection column from reordering
                    var selectionColumn = grid.columns[0]; // Assuming the selection column is the first one
                    var selectionColumnIndex = grid.columns.indexOf(selectionColumn);
                    response.Data.forEach(function (item, index) {
                        var columnName = item.ColumnName;
                        if (columnName !== 'select') {
                            // Show or hide columns
                            if (item.IsVisible) {
                                grid.showColumn(columnName);
                            } else {
                                grid.hideColumn(columnName);
                            }
                            var newIndex = index < selectionColumnIndex ? index : index + 1;
                            grid.reorderColumn(newIndex, grid.columns.find(c => c.field === columnName));
                        }
                    });
                }
            }
        },
        error: function () {
            // Handle errors here
        }
    });
}



function gridSaveColumn() {

    var grid = $("#ExpenseListGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'ExpenseId' || data.DisplayName == 'Expense Receipt') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'ExpenseId' || data.DisplayName == 'Expense Receipt') {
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
        var _url = '/ExpenseManagement/SaveGridColumnDynamic';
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
        toastr.info("Please select Setup Columns.", "Info");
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


$(function () {
    $('[data-toggle="tooltip"]').tooltip()
})
$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function ExpenseApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }
    var statuscode = 2;
    var _url = '/ExpenseManagement/ExpenseApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { id: Id, status: statuscode },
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

function updateTotalAmount() {
    var total = 0;

    // Iterate over each row and sum the Amount values
    $(".POItemPlaces").each(function () {
        var currentAmount = $(this).val();
        if (!isNaN(currentAmount) && currentAmount !== "") {
            total += parseFloat(currentAmount);
        }
    });

    // Set the total amount outside the table in the #totalAmount span
    $("#totalAmount").text(total.toFixed(2));
}

$(document).on("focus", ".GLCodeId", function (e) {
    var $this = $(this);

    // Check if Select2 is already initialized
    if (!$this.data("select2")) {
        $this.select2({
            ajax: {
                url: '/ExpenseManagement/GetGlCodes', // Replace with your API endpoint
                dataType: 'json',
                delay: 250,
                data: function (params) {
                    return {
                        searchTerm: params.term || '',
                        page: params.page || 0,
                        pageSize: 25,
                        crntGlCodeId: $(this).closest('tr').find('.clsGlCode').val()
                    };
                },
                processResults: function (data) {
                    const items = buildHierarchy(data.items);

                    return {
                        results: items.map(item => ({
                            id: item.id,            // Unique identifier for each option
                            text: item.text,        // Text to display
                            parentInfo: item.parentInfo, // Additional info for display
                            depth: item.depth       // For hierarchy indentation
                        })),
                        pagination: {
                            more: data.hasMore
                        }
                    };
                }
            },
            templateResult: formatOption,   // Custom template for options in the dropdown
            templateSelection: formatSelection, // Custom template for selected value
            escapeMarkup: function (markup) {
                return markup;
            }
        });

        $this.select2("open");
    }
});

function buildHierarchy(items) {
    const itemMap = new Map();

    // Initialize all items in a map
    items.forEach(item => {
        itemMap.set(item.Id, {
            id: item.Id,
            text: `${item.GLCode} - ${item.GLName}`,
            parentInfo: item.ParentId ? `Sub of ${item.ParentGLCode} - ${item.ParentGLName}` : item.AccountType,
            parentId: item.ParentId,
            depth: 0, // Default depth
            children: []
        });
    });

    // Build hierarchy relationships and assign depth
    const roots = [];
    itemMap.forEach(item => {
        if (item.parentId) {
            const parent = itemMap.get(item.parentId);
            if (parent) {
                parent.children.push(item);
                item.depth = parent.depth + 1; // Set depth based on parent
            }
        } else {
            roots.push(item);
        }
    });

    // Flatten hierarchy for Select2 while preserving visual structure
    const flattened = [];
    const processNode = (node) => {
        flattened.push(node); // Add the current node
        node.children.forEach(child => processNode(child)); // Process children recursively
    };

    roots.forEach(root => processNode(root));
    return flattened;
}


function formatOption(option) {
    if (!option.id) {
        return option.text; // Handle placeholder or default text
    }

    const depth = option.depth || 0; // Get depth for indentation
    const parentLabel = option.parentInfo || "N/A";

    return $(`
        <div style="display: flex; justify-content: space-between; padding-left: ${depth * 20}px;">
            <span>${option.text}</span>
            <span style="color: #666; font-size: 12px;">${parentLabel}</span>
        </div>
    `);
}

// Custom template for selected value
function formatSelection(option) {
    return option.text.trim();
}


$(document).on("click", "#btnAddNewItem", function (e) {
    var _url = '/ExpenseManagement/AddItemDetail';
    $.ajax({
        url: _url,
        type: 'POST',
        success: function (result) {
            var $newRow = $(result);
            $('#maintable tbody').append($newRow);

        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});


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
    var _url = '/ExpenseManagement/ExpenseApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { expIdS: IdS, status: status, reason: txtReason },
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
    $('#ExpenseListGrid').data('kendoGrid').dataSource.read();
}

function ExpenseReject(Id) {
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
    var _url = '/ExpenseManagement/ExpenseApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { expIdS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#ExpenseListGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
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
                read: "/ExpenseManagement/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function SearchExpense() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ExpenseListGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchExpense();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ExpenseListGrid");
}


function DeleteExpenseItem(that) {
    $(that).closest('tr').remove();
}

function SetGlCodeValue(that) {
    var glCodeId = $(that).val();
    $(that).closest('tr').find(".clsGlCode").val(glCodeId);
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

var fdata = new FormData();
var fileCollection = new Array;
$(document).ready(function () {
    updateTotalAmount();
    $(document).ready(function () {

        $("#btnDelete").click(function () {
            var idArr = [];

            var grid = $("#ExpenseListGrid").data("kendoGrid");

            grid.tbody.find("input:checked").closest("tr").each(function (index) {
                var row = $(this);
                var grid = row.closest(".k-grid").data("kendoGrid");
                var dataItem = grid.dataItem(row);
                idArr.push(dataItem.id);
            });
            var _url = '/ExpenseManagement/Delete';
            if (idArr.length > 0) {
                if (confirm("Are you sure you want to delete selected Expense?")) {
                    $.ajax({
                        url: _url,
                        type: 'POST',
                        dataType: 'json',
                        data: { IdList: idArr },
                        success: function (res) {
                            if (res.Code == 200) {
                                $('#ExpenseListGrid').data('kendoGrid').dataSource.read();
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
                toastr.info('Please select at least one Expense.', "Validation");
            }
        });
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })
});


$('#fUpload').change(function () {
    $("#documents").prepend("");
    var fileInput = document.querySelector('input[type="file"]');
    fileCollection = Array.from(fileInput.files);
    var html = "";
    var files = $('#fUpload').prop("files");
    for (var i = 0; i < files.length; i++) {
        fdata.append("files", files[i]);
        html += '<div class="img-box mtp5"><a href ="#" onClick="removeDiv(this)" id=' + files[i].name + ' class="closeimg"><i class="fas fa-times"></i></a ><div class="file-img align-items-center d-table text-center w-100"><div class="d-table-cell align-middle"><i class="far fa-file-pdf"></i></div></div><div class="img-name" id=' + files[i].name + '>' + files[i].name + '</div></div>'
    }
    $("#documents").prepend(html);
});

$(document).on("submit", "#formExpense", function (e) {
    ExpenseValidation();
    e.preventDefault();
    var form = $(this);
    form.ajaxSubmit({
        beforeSubmit: function (arr, $form, options) {
            if (!form.valid()) {
                return false;
            }
            else {
                var i = 0;
                for (i; i < fileCollection.length; i++) {
                    arr.push({ name: "ExpenseReceiptsViewModels[" + i + "].ReceiptFile", value: fileCollection[i], type: "file" });
                }
                if ($("#singleDoc").val() != "" && $("#singleDoc").val() != undefined) {
                    var Singlefiles = $('#singleDoc').prop("files");
                    arr.push({ name: "ExpenseReceiptsViewModels[" + i + "].ReceiptFile", value: Singlefiles[0], type: "file" });
                }
                return true;
            }
        },
        success: function (res) {
            if (res.Code == 200) {
                window.location.href = "Index";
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
function ExpenseValidation() {
    $("#formExpense").validate({
        rules: {
            ExpenseDate: { required: true },
            ExpenseTypeId: { required: true },
            Amount: { required: true, min: 1 },
            Reason: { required: true, maxlength: 250 },
            PayeeId: { required: true },
            PaymentMethodId: { required: true }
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
    jQuery.validator.addClassRules("GLCodeId", {
        required: true,
    });
}

function removeDiv(that, Id) {
    if (Id == undefined || Id == 0) {

        var fileInput = document.querySelector('input[type="file"]');
        fileCollection = Array.from(fileInput.files);
        var demo = fileCollection.filter(function (obj) {
            return obj.name !== that.id;;
        })
        fileCollection = demo;
        $(that).parent('div').remove();
        return;
    }
    if (confirm('Do you really want to delete this file?')) {
        $(that).parent('div').remove();
        var _url = '/ExpenseManagement/DeleteFile';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { id: Id },
            success: function (res) {
                if (res.Code == 200) {
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Message, "Error");
                }
            }, or: function (err) {
                toastr.error(err, "Error");
            }
        });
    }
}

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function EmployeeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ExpenseManagement/EmployeeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function GLTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/ExpenseManagement/GLTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function AllDelete() {
    var idSArr = [];
    var grid = $("#ExpenseListGrid").data("kendoGrid");

    grid.tbody.find("input:checked").closest("tr").each(function (index) {
        var row = $(this);
        var grid = row.closest(".k-grid").data("kendoGrid");
        var dataItem = grid.dataItem(row);
        if (dataItem.ApprovedStatus == 1) {
            idSArr.push(dataItem.id);
        }
    });

    if (idSArr.length > 0) {


            if (!confirm('Are you sure, you want to Delete ?')) {
                return;
            }
            else {
                $.ajax({
                    type: "POST",
                    url: '/ExpenseManagement/AllDelete',
                    data: { expIdS: idSArr },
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
                    },
                    error: function () {
                        /*toastr.error("Error while inserting data", "Error");*/
                    }
                });
                return false;
            }
       
       
    }
    else {
        toastr.info("Please select at least one pending expense status.", "Validation");
    }
}

function ExportExpenseAllPages() {
    var request = GetGridDataSourceRequest("ExpenseListGrid");
    var dataSource = $("#ExpenseListGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/ExpenseManagement/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}