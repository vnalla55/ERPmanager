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
    var data = $('#DueDate').val();
    if (data == 31) {
        $('.January').text(data);
        $('.March').text(data);
        $('.May').text(data);
        $('.July').text(data);
        $('.August').text(data);
        $('.December').text(data);
        $('.October').text(data);

        $('.April').text(30);
        $('.June').text(30);
        $('.September').text(30);
        $('.November').text(30);

        var year = new Date().getFullYear()
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) {
            $('.February').text(29);
        }
        else {
            $('.February').text(28);

        }
    }
    else if (data == 30) {
        $('.April').text(data);
        $('.June').text(data);
        $('.September').text(data);
        $('.November').text(data);

        $('.January').text(data);
        $('.March').text(data);
        $('.May').text(data);
        $('.July').text(data);
        $('.August').text(data);
        $('.December').text(data);
        $('.October').text(data);

        var year = new Date().getFullYear()
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) {
            $('.February').text(29);
        }
        else {
            $('.February').text(28);
        }
    }
    else if (data == 29) {
        var year = new Date().getFullYear()
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) {
            $('.February').text(29);
        }
        else {
            $('.February').text(28);
        }
        $('.April').text(data);
        $('.June').text(data);
        $('.September').text(data);
        $('.November').text(data);

        $('.January').text(data);
        $('.March').text(data);
        $('.May').text(data);
        $('.July').text(data);
        $('.August').text(data);
        $('.December').text(data);
        $('.October').text(data);
    }
    else {
        $('.prevDuedate').text(data);
    }

    $("#Monthlytbl").hide();
    $("#Yearlytbl").hide();
});


function SearchStateAgency() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#StateAgencyGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchStateAgency();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("StateAgencyGrid");
}

function deleteStateAgency(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/StateAgency/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success(response.Message, "Success");
                    $('#StateAgencyGrid').data('kendoGrid').dataSource.read();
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

function Edit(Id) {
    window.location.href = "/StateAgency/Edit?stateAgencyId=" + Id;
}

$(document).on("click", "#Quarterly", function (e) {
    $("#Quarterlytbl").show();

    $("#Monthlytbl").hide();
    $("#Yearlytbl").hide();
});
$(document).on("click", "#Monthly", function (e) {
    $("#Monthlytbl").show();

    $("#Quarterlytbl").hide();
    $("#Yearlytbl").hide();
});
$(document).on("click", "#Yearly", function (e) {
    $("#Yearlytbl").show();

    $("#Monthlytbl").hide();
    $("#Quarterlytbl").hide();
});

$("input[type=number]").bind('keyup input', function () {

    //var data = $('#DueDate').val();
    //$('.prevDuedate').text(data);

    var data = $('#DueDate').val();
    if (data == 31) {
        $('.January').text(data);
        $('.March').text(data);
        $('.May').text(data);
        $('.July').text(data);
        $('.August').text(data);
        $('.December').text(data);
        $('.October').text(data);

        $('.April').text(30);
        $('.June').text(30);
        $('.September').text(30);
        $('.November').text(30);

        var year = new Date().getFullYear()
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) {
            $('.February').text(29);
        }
        else {
            $('.February').text(28);
        }
    }
    else if (data == 30) {
        $('.April').text(data);
        $('.June').text(data);
        $('.September').text(data);
        $('.November').text(data);

        $('.January').text(data);
        $('.March').text(data);
        $('.May').text(data);
        $('.July').text(data);
        $('.August').text(data);
        $('.December').text(data);
        $('.October').text(data);

        var year = new Date().getFullYear()
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) {
            $('.February').text(29);
        }
        else {
            $('.February').text(28);
        }
    }
    else if (data == 29) {
        var year = new Date().getFullYear()
        if (((year % 4 == 0) && (year % 100 != 0)) || (year % 400 == 0)) {
            $('.February').text(29);
        }
        else {
            $('.February').text(28);
        }

        $('.April').text(data);
        $('.June').text(data);
        $('.September').text(data);
        $('.November').text(data);

        $('.January').text(data);
        $('.March').text(data);
        $('.May').text(data);
        $('.July').text(data);
        $('.August').text(data);
        $('.December').text(data);
        $('.October').text(data);
    }
    else {
        $('.prevDuedate').text(data);
    }
});

function ClearAllFilters(gridName) {
    if ($("form.k-filter-menu button[type='reset']").length > 0) {
        $("form.k-filter-menu button[type='reset']").trigger("click");
    } else if (gridName != undefined && gridName != null && gridName != '') {
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}

$(document).ready(function () {
    $(document).on("submit", "#formStateAgency", function (e) {
        StateAgencyValidation();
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
                    window.location.href = "/StateAgency/Index";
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
        var grid = $("#StateAgencyGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("State Agency", ColumnName)) {
            grid.showColumn("StateName");
        }
        else {
            grid.hideColumn("StateName");
        }
        if (findValueInArray("Tax Department Name", ColumnName)) {
            grid.showColumn("TaxDepartmentName");
        }
        else {
            grid.hideColumn("TaxDepartmentName");
        }
    });
    gridLoadHideColumn();
});


function gridLoadHideColumn() {
    var _url = '/StateAgency/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#StateAgencyGrid").data("kendoGrid");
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
                var grid = $("#StateAgencyGrid").data("kendoGrid");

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

    var grid = $("#StateAgencyGrid").data("kendoGrid");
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
        var _url = '/StateAgency/SaveGridColumnDynamic';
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

$(document).on("click", "#btnCancel", function (e) {
    $("#addStateAgency").modal('hide');
});


$('#datetimepickerDueDate').datetimepicker({
    useCurrent: false,
    format: 'MM/DD/YYYY'
});

function StateAgencyValidation() {
    $("#formStateAgency").validate({
        rules: {
            StateId: { required: true },
            TaxDepartmentName: { required: true, maxlength: 250 },
            DueDate: { required: true }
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

function StateAgencyNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/StateAgency/StateAgencyNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function TaxDepartmentNameFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/StateAgency/TaxDepartmentNameFilter"
            }
        },
        optionLabel: "--Select--"
    });
}
