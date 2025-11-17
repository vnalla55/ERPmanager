function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    $("#LeaseLocationIds").select2({
        placeholder: "Select Lease Locations",
        allowClear: true,
        width: '100'
    });
    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formAFENumber'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $('button').prop('disabled', false);
    }

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });


    $("#btnDelete").click(function () {
        var idArr = [];

        var grid = $("#AFENumberGrid").data("kendoGrid");

        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            idArr.push(dataItem.id);
        });
        var _url = '/AFENumber/Delete';
        if (idArr.length > 0) {
            if (confirm("Are you sure you want to delete selected AFENumbers?")) {
                $.ajax({
                    url: _url,
                    type: 'POST',
                    dataType: 'json',
                    data: { IdList: idArr },
                    success: function (d) {
                        if (d.status) {
                            $('#AFENumberGrid').data('kendoGrid').dataSource.read();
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
            toastr.info('Please select at least one AFE Number.', "Validation");
        }
    });

    $(document).on("change", "#columname", function (e) {
        if ($('#AFENumberGrid').length > 0)
            var grid = $("#AFENumberGrid").data("kendoGrid");
        else
            var grid = $("#ClosedAFENumberGrid").data("kendoGrid");

        var ColumnName = $("#columname").val();
        if (findValueInArray("AFE # / Project #", ColumnName)) {
            grid.showColumn("AFENumberOrAFEProperty");
            grid.dataSource.read();
        } else {
            grid.hideColumn("AFENumberOrAFEProperty");
        }
        if (findValueInArray("Customer Name", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Lease", ColumnName)) {
            grid.showColumn("LeaseLocationName");
        }
        else {
            grid.hideColumn("LeaseLocationName");
        }
        if (findValueInArray("Date Updated", ColumnName)) {
            grid.showColumn("UpdatedDate");
        }
        else {
            grid.hideColumn("UpdatedDate");
        }
        if (findValueInArray("Updated By", ColumnName)) {
            grid.showColumn("UpdatedByName");
        }
        else {
            grid.hideColumn("UpdatedByName");
        }
        if (findValueInArray("Received Date", ColumnName)) {
            grid.showColumn("ReceivedDate");
        }
        else {
            grid.hideColumn("ReceivedDate");
        }
        if (findValueInArray("Start Date", ColumnName)) {
            grid.showColumn("StartDate");
        }
        else {
            grid.hideColumn("StartDate");
        }
        if (findValueInArray("Due Date", ColumnName)) {
            grid.showColumn("DueDate");
        }
        else {
            grid.hideColumn("DueDate");
        }
        if (findValueInArray("End Date", ColumnName)) {
            grid.showColumn("EndDate");
        }
        else {
            grid.hideColumn("EndDate");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
        if (findValueInArray("Approved By", ColumnName)) {
            grid.showColumn("ApprovedBy");
        }
        else {
            grid.hideColumn("ApprovedBy");
        }
        if (findValueInArray("Branch Locations", ColumnName)) {
            grid.showColumn("BranchNames");
        }
        else {
            grid.hideColumn("BranchNames");
        }
        if (findValueInArray("Job Type", ColumnName)) {
            grid.showColumn("JobClassTypeName");
        }
        else {
            grid.hideColumn("JobClassTypeName");
        }
        if (findValueInArray("Billing Type", ColumnName)) {
            grid.showColumn("BillingTypeName");
        }
        else {
            grid.hideColumn("BillingTypeName");
        }
    });
    gridLoadHideColumn();

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#AFENumberGrid').data('kendoGrid');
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
    var grid = $("#AFENumberGrid").data("kendoGrid");

    grid.tbody.find("input:checked").each(function () {
        var row = $(this).closest("tr");
        var approvedStatus = $(this).attr("data-approvedstatus"); // Get the approved status attribute

        if (approvedStatus == "1") { // Check if approved status is 1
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
                    url: '/AFENumber/AFEApproveReject',
                    data: { afeIdS: idSArr, status: status },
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
        toastr.info("Please select at least one AFE when  Status is Pending", "Validation");
    }
}

function gridLoadHideColumn() {
    var _url = '/AFENumber/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#AFENumberGrid").data("kendoGrid");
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
                var grid = $("#AFENumberGrid").data("kendoGrid");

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
    if ($('#AFENumberGrid').length > 0)
        var grid = $("#AFENumberGrid").data("kendoGrid");
    else
        var grid = $("#ClosedAFENumberGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        if (obj != undefined) {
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
        }
    });

    //for (var i = 0; i < columns.length; ++i) {
    //    var data = {};
    //    if (columns[i].hidden) {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = false;
    //        if (data.ColumnName != 'AFENumberId') {
    //            arr.push(data);
    //        }
    //    } else {
    //        data.ColumnName = columns[i].field;
    //        data.DisplayName = columns[i].title;
    //        data.IsVisible = true;
    //        if (data.ColumnName != 'AFENumberId') {
    //            arr.push(data);
    //        }
    //        //arr.push(data);
    //    }
    //}

    //var columnList = JSON.stringify(columnsLists);

    if (arr.length > 0) {
        var _url = '/AFENumber/SaveGridColumnDynamic';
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

function deleteAFENumber(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/AFENumber/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#AFENumberGrid').data('kendoGrid').dataSource.read();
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

function AFEFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/AFENumber/AFEFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function LeaseLocFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/AFENumber/LeaseLocFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function CustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/AFENumber/CustomerFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/AFENumber/ByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ApproveByFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/AFENumber/ApproveByFilter"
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
                read: "/AFENumber/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchAFENumber() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#AFENumberGrid").data("kendoGrid").dataSource.page(1);
    }
}

function ApproveOrReject(AFENumberId, status) {
    var statusText = "";
    if (status == "2") {
        status = 2;
        statusText = "Approve";
    }
    else {
        status = 3;
        statusText = "Reject"
    }

    var result = confirm("Are you sure want to " + statusText + "?");
    if (result) {
        $.ajax({
            type: "POST",
            url: '/AFENumber/ChangeApprovedStatus',
            data: { afeid: AFENumberId, approvedStatus: status },
            dataType: "json",
            success: function (res) {
                if (res.Code == 200) {
                    $('#AFENumberGrid').data('kendoGrid').dataSource.read();
                    toastr.success(res.Message, "Success");
                } else {
                    toastr.error(res.Msg, "Errors");
                }
            },
            error: function () {
                toastr.success("Server get error response.", "Success");
            }
        });
        return false;
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchAFENumber();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("AFENumberGrid");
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

$(document).on("submit", "#formAFENumber", function (e) {
    //reindexLeaseLocationServiceItems();
    AFENumberValidation();
    $('#formAFENumber').find(':input:disabled').prop('disabled', false);
    e.preventDefault();
    var form = $(this);

    form.ajaxSubmit({
        beforeSubmit: function (formData, jqForm, options) {
            form.find(':input:disabled').prop('disabled', false);
            if (!form.valid()) {
                return false;
            }

            console.log("DEBUG: Submitting form with data:");

            formData.forEach(function (entry) {
                console.log(`${entry.name} = ${entry.value}`);
            });

            return true;
        },
        success: function (res) {
            if (res.Code == 200) {
                var customerIdTabs = localStorage.getItem('CustomerIdTabs');
                if (customerIdTabs && parseInt(customerIdTabs) > 0) {
                    localStorage.removeItem('CustomerIdTabs');
                    window.location.href = `/customer/edit?eqCusid=${customerIdTabs}&isListlocation=No&IsViewOnly=False`;
                } else {
                    window.location.href = "Index";
                }
                toastr.success(res.Message, "Success");
            }
            else if (res.Code == 400) {
                toastr.info(res.Message, "Validation");
            }
            else {
                toastr.error(res.Message, "Error");
            }
        },
        error: function () {
            toastr.error("Server get error response.", "Error");
        }
    });

    return false;
});

$(document).ready(function () {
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
$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});
function AFENumberValidation() {
    $("#formAFENumber").validate({
        rules: {
            AFENumberOrAFEProperty: { required: true, maxlength: 100 },
            CustomerId: { required: true },
            LeaseLocationId: { required: true }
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

function AFEApprove(Id) {
    if (!confirm('Are you sure, you want to Approve ?')) {
        return;
    }

    var statuscode = 2;
    var _url = '/AFENumber/AFEApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { afeIdS: Id, status: statuscode },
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

function AFEReject(Id) {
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
    var _url = '/AFENumber/AFEApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { afeIdS: Id, status: statuscode },
        success: function (res) {
            if (res.Code == 200) {
                $('#AFENumberGrid').data('kendoGrid').dataSource.read();
                toastr.success(res.Message, "Success");
            } else {
                toastr.error(res.Message, "Error");
            }
        }, or: function (err) {
            toastr.error(err, "Error");
        }
    });
}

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
    var _url = '/AFENumber/AFEApproveReject';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { afeIdS: IdS, status: status, reason: txtReason },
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
    $('#AFENumberGrid').data('kendoGrid').dataSource.read();
}


//$(document).on("change", "#CustomerId", function () {
//    const customerId = $(this).val();

//    // Reset fields
//    $("#SubCustomerId").empty().append("<option value=''>-- Select Sub Customer --</option>");
//    $("#BranchIds").empty().trigger("chosen:updated");
//    $("#LeaseLocationIds").empty().append("<option value=''>-- Select Lease Location --</option>");

//    if (!customerId) return;

//    // 1. Get Sub Customers
//    $.ajax({
//        url: '/AFENumber/GetSubCustomers?customerId=' + customerId,
//        type: "GET",
//        dataType: "json",
//        success: function (response) {
//            const data = response.Data || [];
//            $.each(data, function (i, item) {
//                $("#SubCustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
//            });
//        },
//        error: function () {
//            toastr.error("Failed to load sub customers.");
//        }
//    });

//    // 2. Get Branches
//    $.ajax({
//        url: '/LeaseLocation/FillBranchsLocations?CustomerId=' + customerId,
//        type: "GET",
//        dataType: "json",
//        success: function (response) {
//            const branches = response.Data?.ListOfBranch || [];
//            $.each(branches, function (i, item) {
//                $("#BranchIds").append(`<option value="${item.Value}">${item.Text}</option>`);
//            });
//            $("#BranchIds").trigger("chosen:updated");
//        },
//        error: function () {
//            toastr.error("Failed to load branch locations.");
//        }
//    });
//});

// On Customer change: populate Sub Customers
//$(document).on("change", "#CustomerId", function () {
//    const customerId = $(this).val();

//    $("#SubCustomerId").empty().append("<option value=''>-- Select Sub Customer --</option>");
//    $("#LeaseLocationIds").empty().append("<option value=''>-- Select Lease Location --</option>");

//    if (!customerId) return;

//    $.ajax({
//        url: '/Common/GetSubCustomers?customerId=' + customerId,
//        type: "GET",
//        dataType: "json",
//        success: function (response) {
//            $.each(response.Data || [], function (i, item) {
//                $("#SubCustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
//            });
//        },
//        error: function () {
//            toastr.error("Failed to load sub customers.");
//        }
//    });
//});
$(document).on("change", "#CustomerId", function () {
    const customerId = $(this).val();

    // reset dependent lists
    setSubCustomerAvailability(true);
    resetJobAndLease();

    if (!customerId) return;

    $.getJSON('/Common/GetSubCustomers', { customerId })
        .done(res => {
            const subs = res.Data || [];
            if (subs.length > 0) {
                setSubCustomerAvailability(true);
                subs.forEach(s =>
                    $("#SubCustomerId").append(`<option value="${s.Value}">${s.Text}</option>`));
            } else {
                // no subs -> disable control, load by customer immediately
                setSubCustomerAvailability(false);
                $.when(
                    loadLeaseByCustomer(customerId),     // you mapped this to /AFENumber/LeaseLocationDdl
                    loadJobTypesByCustomer(customerId)
                );
            }
        })
        .fail(() => toastr.error("Failed to load sub customers."));
});


$(document).on("change", "#BranchIds", function () {
    const selectedBranchIds = $("#BranchIds").val(); // This will be an array since it's multi-select

    $("#CustomerId").empty().append("<option value=''>-- Select Customer --</option>");
    $("#SubCustomerId").empty().append("<option value=''>-- Select Sub Customer --</option>");
    $("#LeaseLocationIds").empty().append("<option value=''>-- Select Lease Location --</option>");

    if (!selectedBranchIds || selectedBranchIds.length === 0) return;

    $.ajax({
        url: '/Common/CustomerFilterByBranch',
        type: "GET",
        data: { branchIds: selectedBranchIds },
        traditional: true,
        dataType: "json",
        success: function (response) {
            if (response && response.length > 0) {
                response.forEach(function (item) {
                    $("#CustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
                });
            } else {
                toastr.warning("No customers found for the selected branch.");
            }
        },
        error: function () {
            toastr.error("Failed to load customers.");
        }
    });
});



//$(document).on("change", "#SubCustomerId", function () {
//    const subCustomerId = $(this).val();
//    $("#JobClassTypeId").empty().append("<option value=''>-- Select Job Type --</option>");
//    //$("#BillingTypeId").empty().append("<option value=''>-- Select Billing Type --</option>");

//    if (!subCustomerId) return;

//    // Load Lease Locations
//    $.ajax({
//        url: '/LeaseLocation/FillLeaseLocationsBySubCustomer?subCustomerId=' + subCustomerId,
//        type: "GET",
//        dataType: "json",
//        success: function (response) {
//            const leases = response.Data || [];
//            $.each(leases, function (i, item) {
//                $("#LeaseLocationIds").append(`<option value="${item.Value}">${item.Text}</option>`);
//            });
//        },
//        error: function () {
//            toastr.error("Failed to load lease locations.");
//        }
//    });

//    // Load Job Types
//    $.ajax({
//        url: '/AFENumber/GetJobTypesBySubCustomer?subCustomerId=' + subCustomerId,
//        type: "GET",
//        dataType: "json",
//        success: function (response) {
//            const jobTypes = response.Data || [];
//            $.each(jobTypes, function (i, item) {
//                $("#JobClassTypeId").append(
//                    `<option value="${item.Value}" data-tax="${item.IsTaxable}">${item.Text}</option>`
//                );
//            });
//        },
//        error: function () {
//            toastr.error("Failed to load job types.");
//        }
//    });
//});

$(document).on("change", "#SubCustomerId", function () {
    const subCustomerId = $(this).val();
    const customerId = $("#CustomerId").val();
    resetJobAndLease();

    if (subCustomerId) {
        $.when(
            loadLeaseBySubCustomer(subCustomerId),
            loadJobTypesBySubCustomer(subCustomerId)
        );
    } else if (customerId) {
        // fallback to customer-level when SubCustomer cleared/not present
        $.when(
            loadLeaseByCustomer(customerId),
            loadJobTypesByCustomer(customerId)
        );
    }
});

$(document).on("change", "#JobClassTypeId", function (e) {
    if ($("#JobClassTypeId").val() == '' || $("#JobClassTypeId").val() == undefined) {
        $("#BillingTypeId").empty();
        $("#BillingTypeId").append("<option value>-- Select --</option>");
        return;
    }

    var JobClassTypeId = $("#JobClassTypeId").val();
    var _url = '/JobTicket/FillBillingTypeBasedOnJobType';
    $.ajax({
        url: _url,
        type: 'POST',
        dataType: 'json',
        data: { jobClassTypeId: JobClassTypeId },
        success: function (response) {
            if (response.Code == 200) {
                $("#BillingTypeId").empty().append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#BillingTypeId").append(
                            `<option value="${response.Data[i].Value}">${response.Data[i].Text}</option>`
                        );
                    }
                }
            } else {
                toastr.warning("No billing types found for the selected job type.");
            }
        },
        error: function () {
            toastr.error("Failed to load billing types.");
        }
    });
});



$('#btnImportAFE').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/AFENumber/UploadExcel";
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
                        '<th style="width:150px">AFE #</th>' +
                        '<th style="width:150px">Customer</th>' +
                        '<th style="width:150px">Lease Location</th>' +
                        '<th style="width:150px">Description</th>' +
                        '<th style="width:150px">Status</th>' +
                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<td>' + res.Data[i].AFENumberOrAFEProperty + '</td>';
                        html += '<td>' + res.Data[i].CustomerName + '</td>';
                        html += '<td>' + res.Data[i].LeaseLocationName + '</td>';
                        html += '<td>' + res.Data[i].Note + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#AFETbl .modal-body").html(html);
                    $("#AFETbl").modal('show');
                }

                $("#AFENumberGrid").data("kendoGrid").dataSource.read();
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

function AFEexportAllPages() {
    var request = GetGridDataSourceRequest("AFENumberGrid");
    var dataSource = $("#AFENumberGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/AFENUmber/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}


function showBranchNameList(data) {
    var branchNames = "";
    if (data != null && data != undefined) {
        if (data.BranchNames != undefined && data.BranchNames != null && data.BranchNames.length > 1)
            if (data.BranchNames.length > 50)
                branchNames = data.BranchNames.replace(/#/g, ",").substring(0, 50) + ' <a href="javascript:void(0)" onClick="ViewMoreBranchList(`' + data.BranchNames + '`,`' + data.AFENumberOrAFEProperty + '`)">...more</a>';
            else
                branchNames = data.BranchNames.replace(/#/g, ",").substring(0, 50);
    }
    return branchNames;
}


function ViewMoreBranchList(branchNames, AFENumberOrAFEProperty) {
    $("#ViewMoreBranches").modal('show');
    $("#ViewMoreBranches .modal-title .modal-title").text(AFENumberOrAFEProperty + " - Branch Locations");

    let namesArray = branchNames.split("#").map(name => name.trim());
    let trhtml = "";
    namesArray.forEach((name, index) => {
        trhtml += `
                    <tr>
                      <td>${index + 1}</td> 
                      <td>${name}</td>      
                    </tr>`;
    });
    $("#ViewMoreBranches #tblViewMoreBranches tbody").html('');
    $("#ViewMoreBranches #tblViewMoreBranches tbody").append(trhtml);
}
function AllDelete() {
    var idSArr = [];
    var grid = $("#AFENumberGrid").data("kendoGrid");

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
                url: '/AFENumber/AllDelete',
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
                }
            });
            return false;
        }
    }
    else {
        toastr.info("Please select at least one AFE.", "Validation");
    }
}
function LoadClosedAFEs() {
    $.ajax({
        url: '/AFENumber/GetAllClosedAFENumbers',
        type: 'GET',
        dataType: 'json',
        success: function (res) {
            if (res.Code === 200 && res.Data && res.Data.length > 0) {
                let grid = $("#AFENumberGrid").data("kendoGrid");
                grid.dataSource.data(res.Data); // Replace existing data
                toastr.success("Closed AFEs loaded successfully.", "Success");
            } else {
                toastr.info("No closed AFEs found.", "Info");
            }
        },
        error: function () {
            toastr.error("Failed to load closed AFEs.", "Error");
        }
    });
}

function resetJobAndLease() {
    $("#JobClassTypeId").empty().append("<option value=''>-- Select Job Type --</option>");
    $("#LeaseLocationIds").empty().append("<option value=''>-- Select Lease Location --</option>");
}

function showSubCustomer(show) {
    const $wrap = $("#SubCustomerId").closest(".form-group, .col, .row"); 
    $("#SubCustomerId").prop("disabled", !show);
    if (show) $wrap.show(); else $wrap.hide();
}

/* Loaders: by Customer */
function loadLeaseByCustomer(customerId) {
    return $.getJSON('/AFENumber/LeaseLocationDdl', { customerId })
        .done(r => (r.Data || []).forEach(it => $("#LeaseLocationIds")
            .append(`<option value="${it.Value}">${it.Text}</option>`)))
        .fail(() => toastr.error("Failed to load lease locations."));
}
function loadJobTypesByCustomer(customerId) {
    return $.getJSON('/AFENumber/GetJobTypesByCustomer', { customerId })
        .done(r => (r.Data || []).forEach(it => $("#JobClassTypeId")
            .append(`<option value="${it.Value}" data-tax="${it.IsTaxable}">${it.Text}</option>`)))
        .fail(() => toastr.error("Failed to load job types."));
}

/* Loaders: by SubCustomer */
function loadLeaseBySubCustomer(subCustomerId) {
    return $.getJSON('/LeaseLocation/FillLeaseLocationsBySubCustomer', { subCustomerId })
        .done(r => (r.Data || []).forEach(it => $("#LeaseLocationIds")
            .append(`<option value="${it.Value}">${it.Text}</option>`)))
        .fail(() => toastr.error("Failed to load lease locations."));
}
function loadJobTypesBySubCustomer(subCustomerId) {
    return $.getJSON('/AFENumber/GetJobTypesBySubCustomer', { subCustomerId })
        .done(r => (r.Data || []).forEach(it => $("#JobClassTypeId")
            .append(`<option value="${it.Value}" data-tax="${it.IsTaxable}">${it.Text}</option>`)))
        .fail(() => toastr.error("Failed to load job types."));
}
function setSubCustomerAvailability(hasSubs) {
    const $sel = $("#SubCustomerId");
    $sel.empty();

    if (hasSubs) {
        $sel.append("<option value=''>-- Select Sub Customer --</option>");
        $sel.prop("disabled", false);
    } else {
        $sel.append("<option value=''>No sub-customers for this customer</option>");
        $sel.prop("disabled", true);
    }

    // if any UI plugin is attached, refresh it safely (no-op if not used)
    $sel.trigger("chosen:updated");
    $sel.trigger("change.select2");
    $sel.trigger("render.bs.select");
}