function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {

    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#JobTicketGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });
    if ($("#IsViewOnly").val() == 'True') {
        var f = document.forms['formJobCommissioner'];
        for (var i = 0, fLen = f.length; i < fLen; i++) {
            f.elements[i].disabled = true;
        }
        $('button').prop('disabled', false);
    }

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
});

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchJobCus() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#CustomerForeman").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchJobCus();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("CustomerForeman");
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

function Delete(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/CustomerRepresentative/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#CustomerForeman').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

$(document).ready(function () {
    $(document).on("submit", "#formJobCommissioner", function (e) {
        JobCommissionerValidation();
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
                    var customerIdTabs = localStorage.getItem('CustomerIdTabs');
                    if (customerIdTabs && parseInt(customerIdTabs) > 0) {
                        localStorage.removeItem('CustomerIdTabs');
                        window.location.href = `/customer/edit?eqCusid=${customerIdTabs}&isListlocation=No&IsViewOnly=False`;
                    } else {
                        window.location.href = "Index";
                    }
                    toastr.success(res.Message, "Success");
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

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
    $(".chosen-select").chosen({
        no_results_text: "Oops, nothing found!"
    });
    $(function () {
        $('[data-toggle="tooltip"]').tooltip()
    })

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });
    $(document).on("change", "#columname", function (e) {
        var grid = $("#CustomerForeman").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Full Name", ColumnName)) {
            grid.showColumn("FullName");
        }
        else {
            grid.hideColumn("FullName");
        }
        if (findValueInArray("Customer Name", ColumnName)) {
            grid.showColumn("CustomerName");
        }
        else {
            grid.hideColumn("CustomerName");
        }
        if (findValueInArray("Date Added", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Branches Name", ColumnName)) {
            grid.showColumn("BranchesName");
        }
        else {
            grid.hideColumn("BranchesName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("ApprovedStatus");
        }
        else {
            grid.hideColumn("ApprovedStatus");
        }
    });
    gridLoadHideColumn();
});


function gridLoadHideColumn() {
    var _url = '/CustomerRepresentative/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#CustomerForeman").data("kendoGrid");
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

                var grid = $("#CustomerForeman").data("kendoGrid");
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

    var grid = $("#CustomerForeman").data("kendoGrid");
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
        var _url = '/CustomerRepresentative/SaveGridColumnDynamic';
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

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function JobCommissionerValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formJobCommissioner").validate({
        rules: {
            CustomerId: { required: true },
            ////BranchsIds: { required: true },
            FirstName: { required: true, maxlength: 100 },
            LastName: { required: true, maxlength: 100 },
            Email: { required: true, email: true, maxlength: 100 },
            Address: { maxlength: 250 },
            //ZipCode: { maxlength: 20 },
            //Phone: { maxlength: 20 },
            Phone: { maxlength: 10, regex: "^[0-9]{10}$" },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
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


$(document).on("change", "#StateId", function (e) {
    var _url = '/LeaseLocation/FillCountyDdl?stateId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#CountyId").empty();
                $("#CountyId").append("<option value>-- Select --</option>");
                $("#CityId").empty();
                $("#CityId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#CountyId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                $("#CountyId").empty();
                $("#CountyId").append("<option value>-- Select --</option>");
                $("#CityId").empty();
                $("#CityId").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", "#CountyId", function (e) {
    var _url = '/LeaseLocation/FillCityDdl?countyId=' + $(this).val();
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != undefined) {
                $("#CityId").empty();
                $("#CityId").append("<option value>-- Select --</option>");
                if (response.Data.length > 0) {
                    for (var i = 0; i < response.Data.length; i++) {
                        $("#CityId").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
                    }
                    /*$("#ItemClassId").val(response.Data[0].Value);*/
                }
            }
            else {
                $("#CityId").empty();
                $("#CityId").append("<option value>-- Select --</option>");
            }
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

function CustomerFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/CustomerRepresentative/CustomerFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function CustomerForemanFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/CustomerRepresentative/CustomerForemanFilter"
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
                read: "/CustomerRepresentative/StatusFilter"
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
                read: "/CustomerRepresentative/ApproveByFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

// SuperAdmin only Grid approve /reject
function ApproveOrReject(id, status) {
    var statusText = "";
    if (status == "2") {
        if (!confirm('Are you sure, you want to Approve ?')) {
            return;
        }
        else {
            $.ajax({
                type: "POST",
                url: '/CustomerRepresentative/ChangeApprovedStatus',
                data: { ids: id, approvedStatus: status },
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
    else if (status == "1") {
        if (!confirm('Are you sure, you want to Unapprove this Customer Representative?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(EquipmentGLCodeId);
            $("#statusCode").val(1);
            $("#lblReason").text("Unapprove Reason ")
            $("#modal-common .modal-title").text("Unapprove Reason");
            return;
        }
        status = 1;
        statusText = "Unapprove";
    }
    else {
        if (!confirm('Are you sure, you want to Reject ?')) {
            return;
        }
        else {
            $("#modal-common").modal('show');
            $("#id").val(id);
            $("#statusCode").val(3)
            $("#lblReason").text("Reject Reason ")
            $("#modal-common .modal-title").text("Reject Reason");
            return;
        }
    }

}

function AllJTApproveOrReject(status) {
    var idSArr = [];
    var grid = $("#CustomerForeman").data("kendoGrid");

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
                    url: '/CustomerRepresentative/ChangeApprovedStatus',
                    data: { ids: idSArr, approvedStatus: status },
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
        toastr.info("Please select at least one Customer Representative When the status is pending.", "Validation");
    }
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

    var statuscode = 3;
    $.ajax({
        type: "POST",
        url: '/CustomerRepresentative/ChangeApprovedStatus',
        data: { ids: IdS, approvedStatus: status, reason: txtReason },
        dataType: "json",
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

        },
        error: function () {
            /*toastr.error("Error while inserting data", "Error");*/
        }
    });


});
function ClearCommonModal() {
    $("#modal-common").modal('hide');
    $("#txtReason").val("");
    $("#id").val('');
    $("#idsList").val('');
}

function CommonGridRefresh() {
    $('#CustomerForeman').data('kendoGrid').dataSource.read();
}
$('#btnImportCustomer').click(function () {
    if ($('#FileUpload')[0].files[0] == undefined || $('#FileUpload')[0].files[0].length <= 0) {
        toastr.info("Please choose file.", "Validation");
        return;
    }
    var url = "/CustomerRepresentative/CustomerRepresentativeUploadExcel";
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
                        '<th style="width:150px">Customer</th>' +
                        '<th style="width:150px">First Name</th>' +
                        '<th style="width:150px">Last Name</th>' +
                        '<th style="width:150px">Phone</th>' +
                        '<th style="width:150px">Description / Note</th>' +
                        '<th style="width:150px">Address</th>' +
                        '<th style="width:150px">State</th>' +
                        '<th style="width:150px">County</th>' +
                        '<th style="width:150px">City</th>' +
                        '<th style="width:150px">Zip Code</th>' +
                        '<th style="width:150px">Reject Reason</th>' +
                        '</tr></thead ><tbody><tr>';
                    for (var i = 0; i < res.Data.length; i++) {
                        html += '<tr><td>' + res.Data[i].CustomerName + '</td>';
                        html += '<td>' + res.Data[i].FirstName + '</td>';
                        html += '<td>' + res.Data[i].LastName + '</td>';
                        html += '<td>' + res.Data[i].Phone + '</td>';
                        html += '<td>' + res.Data[i].Description + '</td>';
                        html += '<td>' + res.Data[i].Address + '</td>';
                        html += '<td>' + res.Data[i].State + '</td>';
                        html += '<td>' + res.Data[i].County + '</td>';
                        html += '<td>' + res.Data[i].City + '</td>';
                        html += '<td>' + res.Data[i].ZipCode + '</td>';
                        html += '<td>' + res.Data[i].RejectReason + '</td></tr>';
                    }

                    html += '</tr></tbody></table>'

                    $("#CustomberTbl .modal-body").html(html);
                    $("#CustomberTbl").modal('show');
                }

                $("#CustomerForeman").data("kendoGrid").dataSource.read();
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

function exportAllPages() {
    var request = GetGridDataSourceRequest("CustomerForeman");
    var dataSource = $("#CustomerForeman").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/CustomerRepresentative/ExportAllCustomerRepresentative' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}
function GetGridDataSourceRequest(gridName) {
    var grid = $("#" + gridName).data("kendoGrid");
    var parameterMap = grid.dataSource.transport.parameterMap;
    var sortData = grid.dataSource.sort();
    var filterData = grid.dataSource.filter();
    if (filterData != null && filterData != '') {
        $.each(filterData.filters, function (i, item) {
            item.value = isNaN(item.value) == true ? item.value.replace('&', '%26') : item.value;
            item.field = isNaN(item.field) == true ? item.field.replace('&', '%26') : item.field;
            item.value = isNaN(item.value) == true ? item.value.replace('#', '%23') : item.value;
        });
    }
    var groupData = grid.dataSource.group();
    var pageSizeData = grid.dataSource.pageSize();
    var pageData = grid.dataSource.page();
    var data = parameterMap({ sort: sortData, filter: filterData, group: groupData, page: pageData, pageSize: pageSizeData });
    var request = decodeURIComponent($.param(data));
    return request;
}

//$(document).on("change", "#CustomerId", function (e) {
//    var _url = '/CustomerRepresentative/FillCustBranchs?custId=' + $(this).val();
//    $.ajax({
//        url: _url,
//        type: "Get",
//        dataType: "json",
//        traditional: true,
//        contentType: "application/json; charset=utf-8",
//        success: function (response, Status, xhr) {
//            if (response.Code == 200 && response.Data != undefined) {
//                $("#BranchsIds").empty();
//                //$("#BranchsIds").append("<option value>-- Select --</option>");

//                if (response.Data.length > 0) {
//                    for (var i = 0; i < response.Data.length; i++) {
//                        $("#BranchsIds").append("<option value='" + response.Data[i].Value + "'>" + response.Data[i].Text + "</option>");
//                    }
//                }
//                $("#BranchsIds").trigger("chosen:updated");
//            }
//            else {
//                $("#BranchsIds").empty();
//                //$("#BranchsIds").append("<option value>-- Select --</option>");
//            }
//        },
//        error: function () {
//            //NotifyMsg("An error has occured!!!", "danger");
//        }
//    });

//});
$(document).on("change", "#CustomerId", function () {
    const customerId = $(this).val();
    $("#SubCustomerId").empty().append("<option value=''>-- Select Sub Customer --</option>");

    if (!customerId) return;

    $.ajax({
        url: '/Common/GetSubCustomers?customerId=' + customerId,
        type: "GET",
        dataType: "json",
        success: function (response) {
            $.each(response.Data || [], function (i, item) {
                $("#SubCustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
            });
        },
        error: function () {
            toastr.error("Failed to load sub customers.");
        }
    });
});

$(document).on("change", "#BranchsIds", function () {
    const selectedBranchIds = $("#BranchsIds").val(); // This will be an array since it's multi-select

    $("#CustomerId").empty().append("<option value=''>-- Select Customer --</option>");
    $("#SubCustomerId").empty().append("<option value=''>-- Select Sub Customer --</option>");

    if (!selectedBranchIds || selectedBranchIds.length === 0) return;

    $.ajax({
        url: '/Common/CustomerFilterByBranch',
        type: "GET",
        data: { branchIds: selectedBranchIds },
        traditional: true,
        dataType: "json",
        success: function (response) {
            debugger;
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

//$(document).on("change", "#CustomerId", function (e) {
//    var customerId = $(this).val();
//    var selectedSubCustomerId = $("#HiddenSubCustomerId").val();

//    $("#SubCustomerId").empty().append('<option value="">-- Select Sub-Customer --</option>');

//    if (!customerId) return;

//    $.ajax({
//        url: '/CustomerRepresentative/GetSubCustomers?parentCustomerId=' + customerId,
//        type: 'GET',
//        success: function (res) {
//            console.log("API Response:", res);

//            if (Array.isArray(res) && res.length > 0) {
//                $.each(res, function (i, item) {
//                    $("#SubCustomerId").append(`<option value="${item.Value}">${item.Text}</option>`);
//                });
//            } else {
//                toastr.info("No sub-customers found.");
//            }
//        },
//        error: function () {
//            toastr.error("Failed to load sub-customers.", "Error");
//        }
//    });
//});

function showMoreBranches(data) {
    var ItemClassName = "";
    if (data != null && data != undefined) {
        if (data.BranchesName != null && data.BranchesName.length > 1)
            if (data.BranchesName.length > 40)
                ItemClassName = data.BranchesName.replace(/@,@ /g, ", ").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewBranches(`' + data.BranchesName + '`,`' + data.CustomerName + '`)">...more</a>';
            else
                ItemClassName = data.BranchesName.replace(/@,@ /g, ", ");
    }
    return ItemClassName;
}


function ViewBranches(ItemClassName, VendorName) {
    $("#ViewNote").modal('show');
    $("#ViewNote .modal-title .modal-title").text(VendorName + " - Branch");
    $('#BranchTable tbody').html('');
    const tableBody = $('#BranchTable tbody');
    ItemClassName.split("@,@").forEach((name, index) => {
        const row = `
<tr>
<td>${index + 1}</td>
<td>${name.trim()}</td>
</tr>`;
        tableBody.append(row); // Append the row to the table body
    });
    $("#ViewNote").modal('show');
}

function AllDelete() {
    var idSArr = [];
    var grid = $("#CustomerForeman").data("kendoGrid");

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
                url: '/CustomerRepresentative/AllDelete',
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
        toastr.info("Please select at least one Customer Representative.", "Validation");
    }
}