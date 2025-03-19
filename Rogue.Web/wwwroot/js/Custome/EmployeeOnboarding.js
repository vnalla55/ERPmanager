function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

$(document).ready(function () {

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $("#EmpId").change(function () {
        var empId = $(this).val();

        var _url = '/EmployeeOnboarding/GetSupervisor';
        $.ajax({
            url: _url,
            type: 'POST',
            dataType: 'json',
            data: { empId: empId },
            success: function (res) {
                $('#txtSupervisor').val('');
                if (res.Code != "404") {
                    $('#txtSupervisor').val(res.Data);
                } else {
                    /*toastr.info("No data found.", "Info");*/
                }
            },
            error: function (jqXHR) {
            },
            complete: function (jqXHR, status) {
            }
        });
    });

    $("#TemplateId").change(function () {
        if ($(this).val() != null && $(this).val() != "") {

            $("#hdnTemplateName").val($(this).find("option:selected").text());

            var _url = '/EmployeeOnboarding/AddOnboardingTaskPartial?templateId=' + $(this).val();
            $.ajax({
                url: _url,
                type: 'GET',
                data: "",
                contentType: 'application/json; charset=utf-8',
                success: function (data) {
                    if (data != null) {
                        $("#partialDiv").html(data);
                        $(function () {
                            $('.ddatetimepickers').datetimepicker({
                                format: 'MM/DD/YYYY'
                            });
                        });
                    } else {
                        toastr.info("No data found.", "Info");
                    }
                },
                error: function (jqXHR) {
                },
                complete: function (jqXHR, status) {
                }
            });
        }
    });

    $(document).on("submit", "#formEmployeeOnboarding", function (e) {
        EmpOnboarTemplateValidation();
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
                    window.location.href = "/EmployeeOnboarding/Index";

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
        var grid = $("#EmployeeOnboardingGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Employee Name", ColumnName)) {
            grid.showColumn("EmployeeName");
        }
        else {
            grid.hideColumn("EmployeeName");
        }
        if (findValueInArray("Supervisor", ColumnName)) {
            grid.showColumn("SupvisorName");
        }
        else {
            grid.hideColumn("SupvisorName");
        }
        if (findValueInArray("Status", ColumnName)) {
            grid.showColumn("Status");
        }
        else {
            grid.hideColumn("Status");
        }
        if (findValueInArray("Onboarding Template Name", ColumnName)) {
            grid.showColumn("TemplateName");
        }
        else {
            grid.hideColumn("TemplateName");
        }
        if (findValueInArray("Date Created", ColumnName)) {
            grid.showColumn("CreatedDate");
        }
        else {
            grid.hideColumn("CreatedDate");
        }
        if (findValueInArray("Progress", ColumnName)) {
            grid.showColumn("OnboardingStatus");
        }
        else {
            grid.hideColumn("OnboardingStatus");
        }
    });
    gridLoadHideColumn();

});

function gridLoadHideColumn() {
    var _url = '/EmployeeOnboarding/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#EmployeeOnboardingGrid").data("kendoGrid");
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
                var grid = $("#EmployeeOnboardingGrid").data("kendoGrid");

                if (grid != undefined) {
                    for (var i = 0; i < newOrder.length; i++) {
                        var field = newOrder[i];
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

    var grid = $("#EmployeeOnboardingGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = new Array();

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
        var _url = '/EmployeeOnboarding/SaveGridColumnDynamic';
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


function EmpOnboarTemplateValidation() {
    $("#formEmployeeOnboarding").validate({
        rules: {
            EmpId: { required: true },
            TemplateId: { required: true }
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


function SearchEmployeeOnboard() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#EmployeeOnboardingGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchEmployeeOnboard();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("EmployeeOnboardingGrid");
}

function GetFilteData(val) {
    FilterValue = val;
    $("#EmployeeOnboardingGrid").data("kendoGrid").dataSource.page(1);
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

function deleteEmployeeOnBoarding(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/EmployeeOnboarding/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#EmployeeOnboardingGrid').data('kendoGrid').dataSource.read();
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




function EmployeeOnboardingEmployeeNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/EmployeeOnboarding/EmployeeOnboardingEmployeeNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function EmployeeOnboardingSupervisorFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/EmployeeOnboarding/EmployeeOnboardingSupervisorFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function EmployeeOnboardingStatusFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/EmployeeOnboarding/EmployeeOnboardingStatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
function EmployeeOnboardingTemplateNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/EmployeeOnboarding/EmployeeOnboardingTemplateNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
