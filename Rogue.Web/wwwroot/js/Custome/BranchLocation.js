$(document).ready(function () {

    //if ($("#IsViewOnly").val() == 'True') {
    //    var f = document.forms['formBranchLocation'];
    //    for (var i = 0, fLen = f.length; i < fLen; i++) {
    //        f.elements[i].disabled = true;
    //    }

    //    $('button').prop('disabled', false);
    //}

    $(document).on("submit", "#formBranchLocation", function (e) {
        BranchLocationValidation();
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
                    window.location.href = "Index";
                    toastr.success(res.Message, "Success");
                } else if (res.Code == 400) {
                    toastr.info(res.Message, "Validation");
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

    //$(document).on("change", "#BranchAdminId", function (e) {
    //    var _url = '/BranchLocation/FillUserDetail?userId=' + $(this).val();
    //    $.ajax({
    //        url: _url,
    //        type: "Get",
    //        dataType: "json",
    //        traditional: true,
    //        contentType: "application/json; charset=utf-8",
    //        success: function (response, Status, xhr) {
    //            if (response.Code == 200 && response.Data != undefined) {
    //                $("#BranchAdminUserEmail").val(response.Data.UserEmail);
    //                $("#BranchAdminUserName").val(response.Data.UserName);
    //            }
    //        },
    //        error: function () {
    //            //NotifyMsg("An error has occured!!!", "danger");
    //        }
    //    });

    //});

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
        var grid = $("#BranchLocationGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Branch Profile Name", ColumnName)) {
            grid.showColumn("BranchProfileName");
        }
        else {
            grid.hideColumn("BranchProfileName");
        }
        if (findValueInArray("Address", ColumnName)) {
            grid.showColumn("Address");
        }
        else {
            grid.hideColumn("Address");
        }
        if (findValueInArray("City", ColumnName)) {
            grid.showColumn("City");
        }
        else {
            grid.hideColumn("City");
        }
        if (findValueInArray("Zip Code", ColumnName)) {
            grid.showColumn("ZipCode");
        }
        else {
            grid.hideColumn("ZipCode");
        }
        if (findValueInArray("Date Added", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }

    });
    gridLoadHideColumn();

    $(document).on("change", "#BranchUsercolumname", function (e) {
        var grid = $("#BranchUserGrid").data("kendoGrid");
        var ColumnName = $("#BranchUsercolumname").val();
        if (findValueInArray("Name", ColumnName)) {
            grid.showColumn("Name");
        }
        else {
            grid.hideColumn("Name");
        }
        if (findValueInArray("Role", ColumnName)) {
            grid.showColumn("RoleName");
        }
        else {
            grid.hideColumn("RoleName");
        }
        if (findValueInArray("Department(s)", ColumnName)) {
            grid.showColumn("DepartmentName");
        }
        else {
            grid.hideColumn("DepartmentName");
        }
        if (findValueInArray("Branch Name", ColumnName)) {
            grid.showColumn("BranchName");
        }
        else {
            grid.hideColumn("BranchName");
        }
    });
    gridLoadHideColumnBranchUser();
});

function gridLoadHideColumn() {
    var _url = '/BranchLocation/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#BranchLocationGrid").data("kendoGrid");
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
                var grid = $("#BranchLocationGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                grid.reorderColumn(i, this);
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

    var grid = $("#BranchLocationGrid").data("kendoGrid");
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
        var _url = '/BranchLocation/SaveGridColumnDynamic';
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

function gridLoadHideColumnBranchUser() {
    var _url = '/BranchLocation/GetGridColumnDynamicBranchUser';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#BranchUserGrid").data("kendoGrid");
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
                var grid = $("#BranchUserGrid").data("kendoGrid");

                for (var i = 0; i < newOrder.length; i++) {
                    var field = newOrder[i];
                    if (grid != undefined) {
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                grid.reorderColumn(i, this);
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


function gridSaveColumnBranchUser() {

    var grid = $("#BranchUserGrid").data("kendoGrid");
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
        var _url = '/BranchLocation/SaveGridColumnDynamicBranchUser';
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
$("#BranchUsercolumname").selectpicker({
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

function BranchLocationValidation() {
    $.validator.addMethod('regex', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid Phone number.');

    $.validator.addMethod('regexes', function (value, element, param) {
        return this.optional(element) ||
            value.match(typeof param == 'string' ? new RegExp(param) : param);
    }, 'Please enter valid zipcode like 00000-0000.');

    $("#formBranchLocation").validate({
        rules: {
            BranchProfileName: { required: true, maxlength: 100 },
            CustomerIds: { required: true },
            Address: { maxlength: 250 },
            ZipCode: { maxlength: 10, regexes: "^[0-9]{5}(?:-[0-9]{4})?$" },
            PhoneNumber: { maxlength: 10, regex: "^[0-9]{10}$" },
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

function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function ReadParamTransportBrcUsr() {
    var SearchText = document.getElementById('SearchBrcUsrText').value;
    var BranchId = document.getElementById('branchId').value;
    return {
        SearchText: SearchText,
        BranchId: BranchId,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });
});
$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchBranchLocation() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#BranchLocationGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchBranchLocation();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("BranchLocationGrid");
}

function deleteBranchRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/BranchLocation/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#BranchLocationGrid').data('kendoGrid').dataSource.read();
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

function SearchBrcUsr() {
    if (document.getElementById('SearchBrcUsrText').value != null && document.getElementById('SearchBrcUsrText').value.trim() != '') {
        $("#BranchUserGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchBrcUsrText").keypress(function (event) {
    if (event.which == 13) {
        SearchBrcUsr();
    }
});

function ClearBrcUsrSearch() {
    $("#SearchBrcUsrText").val('');
    ClearAllFilters("BranchUserGrid");
}

function deleteUserRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/User/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                $('#BranchUserGrid').data('kendoGrid').dataSource.read();
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

//function EditRecord(id) {
//    // window.location = "/User/Edit?Id=" + id;
//    var branchId = $("#branchId").val() != '' ? $("#branchId").val() : 0;
//    window.location = "/User/Edit?Id=" + id + "&location=branchlocation&branchId=" + branchId;
//}

function EditRecord(id) {
    var branchId = $("#branchId").val() != '' ? $("#branchId").val() : 0;
    window.location = "/User/Edit?Id=" + id + "&location=branchlocation&branchId=" + branchId;
}

function ViewUserRecord(id) {
    //window.location = "/User/Edit?Id=" + id + "&ViewOnly=True"; // now viewonly new detail view functionality so..
    var branchId = $("#branchId").val() != '' ? $("#branchId").val() : 0;
    window.location = "/User/Views?Id=" + id + "&location=branchlocation&branchId=" + branchId;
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

$(document).on("change", "#StateId", function (e) {
    var _url = '/BranchLocation/FillCountyDdl?stateId=' + $(this).val();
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
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});

$(document).on("change", "#CountyId", function (e) {
    var _url = '/BranchLocation/FillCityDdl?countyId=' + $(this).val();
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
        },
        error: function () {
            //NotifyMsg("An error has occured!!!", "danger");
        }
    });

});


function BranchLocationBrnachNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/BranchLocation/BranchLocationBrnachNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function BranchLocationCityFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/BranchLocation/BranchLocationCityFilter"
            }
        },
        optionLabel: "--Select--"
    });
}


function BranchUserNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/BranchLocation/BranchUserNameFilter?branchLocationId=" + $('#branchId').val()
            }
        },
        optionLabel: "--Select--"
    });
}
function BranchUserDepartmentNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/BranchLocation/BranchUserDepartmentNameFilter?branchLocationId=" + $('#branchId').val()
            }
        },
        optionLabel: "--Select--"
    });
}
function BranchUserBranchNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/BranchLocation/BranchUserBranchNameFilter?branchLocationId=" + $('#branchId').val()
            }
        },
        optionLabel: "--Select--"
    });
}

function ShowMoreDetail(data, type) {
    var branchesName = "";
    if (type == "Cust") {
        if (data != null && data != undefined) {
            if (data.CustomerName != null && data.CustomerName.length > 1)
                if (data.CustomerName.length > 40)
                    branchesName = data.CustomerName.replace(/@,@ /g, ", ").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + type + '`,`' + data.CustomerName + '`,`' + data.BranchProfileName + '`)">...more</a>';
                else
                    branchesName = data.CustomerName.replace(/@,@ /g, ", ");
        }
    } else if (type == "BillType") {
        if (data != null && data != undefined) {
            if (data.BillingTypeName != null && data.BillingTypeName.length > 1)
                if (data.BillingTypeName.length > 40)
                    branchesName = data.BillingTypeName.replace(/@,@ /g, ", ").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + type + '`,`' + data.BillingTypeName + '`,`' + data.BranchProfileName + '`)">...more</a>';
                else
                    branchesName = data.BillingTypeName.replace(/@,@ /g, ", ");
        }
    }
    else if (type == "JobType") {
        if (data != null && data != undefined) {
            if (data.JobTypeName != null && data.JobTypeName.length > 1)
                if (data.JobTypeName.length > 40)
                    branchesName = data.JobTypeName.replace(/@,@ /g, ", ").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + type + '`,`' + data.JobTypeName + '`,`' + data.BranchProfileName + '`)">...more</a>';
                else
                    branchesName = data.JobTypeName.replace(/@,@ /g, ", ");
        }
    }
    else if (type == "Itemclass") {
        if (data != null && data != undefined) {
            if (data.ItemClassName != null && data.ItemClassName.length > 1)
                if (data.ItemClassName.length > 40)
                    branchesName = data.ItemClassName.replace(/@,@ /g, ", ").substring(0, 40) + ' <a href="javascript: void (0)" onClick="ViewLeaseLocation(`' + type + '`,`' + data.ItemClassName + '`,`' + data.BranchProfileName + '`)">...more</a>';
                else
                    branchesName = data.ItemClassName.replace(/@,@ /g, ", ");
        }
    }
    return branchesName;
}
function ViewLeaseLocation(type, BranchName, BilingTypeName) {
    $("#ViewNote").modal('show');

    if (type == "Cust") {
        $("#ViewNote .modal-title .modal-title").text(BilingTypeName + " - Customers");
        const tableHead = $('#BranchTable thead');
        const tableBody = $('#BranchTable tbody');
        tableHead.empty();
        tableBody.empty();

        const hrow= `<tr>
                                <th>#</th>
                                <th>Customer</th>
                            </tr>`;
        tableHead.append(hrow);
        BranchName.split("@,@").forEach((name, index) => {
            const row = `
        <tr>
            <td>${index + 1}</td>
            <td>${name.trim()}</td>
        </tr>`;
            tableBody.append(row); // Append the row to the table body
        });
    }
    else if (type == "BillType") {
        $("#ViewNote .modal-title .modal-title").text(BilingTypeName + " - Billing Types");
        const tableHead = $('#BranchTable thead');
        const tableBody = $('#BranchTable tbody');
        tableHead.empty();
        tableBody.empty();

        const hrow = `<tr>
                                <th>#</th>
                                <th>Billing Type</th>
                            </tr>`;
        tableHead.append(hrow);
        BranchName.split("@,@").forEach((name, index) => {
            const row = `
        <tr>
            <td>${index + 1}</td>
            <td>${name.trim()}</td>
        </tr>`;
            tableBody.append(row); // Append the row to the table body
        });
    }
    else if (type == "JobType") {
        $("#ViewNote .modal-title .modal-title").text(BilingTypeName + " - Job Types");
        const tableHead = $('#BranchTable thead');
        const tableBody = $('#BranchTable tbody');
        tableHead.empty();
        tableBody.empty();

        const hrow = `<tr>
                                <th>#</th>
                                <th>Job Type</th>
                            </tr>`;
        tableHead.append(hrow);
        BranchName.split("@,@").forEach((name, index) => {
            const row = `
        <tr>
            <td>${index + 1}</td>
            <td>${name.trim()}</td>
        </tr>`;
            tableBody.append(row); // Append the row to the table body
        });
    }
    else if (type == "Itemclass") {
        $("#ViewNote .modal-title .modal-title").text(BilingTypeName + " - ItemClass");
        const tableHead = $('#BranchTable thead');
        const tableBody = $('#BranchTable tbody');
        tableHead.empty();
        tableBody.empty();

        const hrow = `<tr>
                                <th>#</th>
                                <th>Item Class</th>
                            </tr>`;
        tableHead.append(hrow);
        BranchName.split("@,@").forEach((name, index) => {
            const row = `
        <tr>
            <td>${index + 1}</td>
            <td>${name.trim()}</td>
        </tr>`;
            tableBody.append(row); // Append the row to the table body
        });
    }
    $("#ViewNote").modal('show');
}