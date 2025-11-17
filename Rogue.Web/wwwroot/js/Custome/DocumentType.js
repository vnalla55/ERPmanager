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
});

$(function () {
    $('#datetimepicker1, #datetimepicker2').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

function SearchDocumentType() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#DocumentTypeGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchDocumentType();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("DocumentTypeGrid");
}

function deleteDocumentType(id) {
    $("#deleteDocumentModal").modal('show');
    $("#id").val(id);
}

$(document).on("click", "#btnDeleteDocumentModal", function (e) {
    var id = $("#id").val();
    var _url = "/DocumentType/Delete?Id=" + id;
    $.ajax({
        url: _url,
        success: function (response) {
            if (response.Code == 200) {
                toastr.success(response.Message, "Success");
                $("#deleteDocumentModal").modal('hide');
                $('#DocumentTypeGrid').data('kendoGrid').dataSource.read();
            } else {
                toastr.error(response.Message, "Error");
            }
        },
        error: function (jqXHR) {
            toastr.error("Internal server error", "Error");
            $("#deleteDocumentModal").modal('hide');
        },
        complete: function (jqXHR, status) {
            $("#deleteDocumentModal").modal('hide');
        }
    });
});

function Edit(Id) {
    var _url = '/DocumentType/Edit';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { documentTypeId: Id },
        success: function (result) {
            $("#addDocumentType").modal('show');
            $("#addDocumentType .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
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

$(document).ready(function () {
    $(document).on("submit", "#formDocumentType", function (e) {
        PriceSheetValidation();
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
                    $("#addDocumentType").modal('hide');
                    window.location.href = "/DocumentType/Index";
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
        var grid = $("#DocumentTypeGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Document Type", ColumnName)) {
            grid.showColumn("DocumentTypeName");
        }
        else {
            grid.hideColumn("DocumentTypeName");
        }
        if (findValueInArray("Document Location", ColumnName)) {
            grid.showColumn("DocumentLocation");
        }
        else {
            grid.hideColumn("DocumentLocation");
        }
    });
    gridLoadHideColumn();
});


function gridLoadHideColumn() {
    var _url = '/DocumentType/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#DocumentTypeGrid").data("kendoGrid");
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
                var grid = $("#DocumentTypeGrid").data("kendoGrid");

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

    var grid = $("#DocumentTypeGrid").data("kendoGrid");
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
        var _url = '/DocumentType/SaveGridColumnDynamic';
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

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

$(document).on("click", "#btnCancel", function (e) {
    $("#addDocumentType").modal('hide');
});

$(document).on("click", "#btnAddNewDocumentType", function (e) {
    var _url = '/DocumentType/AddDocumentType';
    $.ajax({
        url: _url,
        type: 'POST',
        success: function (result) {
            $("#addDocumentType").modal('show');
            $("#addDocumentType .modal-body").html(result);
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function PriceSheetValidation() {
    $("#formDocumentType").validate({
        rules: {
            DocumentTypeName: { required: true, maxlength: 250 },
            DocumentLocationId: { required: true }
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

function DocumentTypeFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/DocumentType/DocumentTypeFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function DocumentLocationFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/DocumentType/DocumentLocationFilter"
            }
        },
        optionLabel: "--Select--"
    });
}