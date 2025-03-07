function ReadParamTransport() {
    var SearchText = document.getElementById('SearchText').value;
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    }
}

function SearchItemCode() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#ItemGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchItemCode();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("ItemGrid");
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
//function onGridDataBound(e) {
//    var grid = e.sender;
//    grid.refresh();
//}

function StatusFilterItem(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Name",
        dataValueField: "Value",
        dataSource: {
            transport: {
                read: "/ItemCodes/StatusFilterItem"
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
                read: "/ItemCodes/StatusFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

$(document).ready(function () {
    $(".filter").click(function () {
        $(this).toggleClass("active");
    });

    $("#GLCodeIdIncome").select2({
        templateResult: function (option) {
            if (!option.id) {
                return option.text;
            }
            // Get the parent label from the data attribute
            var parentLabel = $(option.element).data('parent-label');
            var $option = $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
            return $option;
        },
        templateSelection: function (option) {
            return option.text;
        }
    });

    $("#GLCodeExpenseNonBillable").select2({
        templateResult: function (option) {
            if (!option.id) {
                return option.text;
            }
            // Get the parent label from the data attribute
            var parentLabel = $(option.element).data('parent-label');
            var $option = $(
                '<div style="display: flex; justify-content: space-between;">' +
                '<span>' + option.text + '</span>' +
                '<span style="color: #666;">' + parentLabel + '</span>' +
                '</div>'
            );
            return $option;
        },
        templateSelection: function (option) {
            return option.text;
        }
    });


    if ($("#IsAttachItemToEmployeeTitle").prop("checked") == false) {
        $('#EmployeeTitleId').val('');
        $('.AttachItemToEmployeeTitle').hide();
    }
    else {
        $('.AttachItemToEmployeeTitle').show();
    }


    var CurrentTab = localStorage.getItem("CurrentTab");
    if (CurrentTab != undefined && CurrentTab != "" && CurrentTab != null) {
        $(CurrentTab).trigger('click');
    }

    $('input[type=radio][name=IsCustomerRate]').change(function () {
        if ($('input[name=IsCustomerRate]:checked').val() == "True") {
            $("#PriceSheetClassCategoryId").addClass("priceSheetCatRequired");
        }
        else {
            $("#PriceSheetClassCategoryId").removeClass("priceSheetCatRequired");
        }
    });

    $("#btnDelete").click(function () {
        var idArr = [];

        var grid = $("#ItemCodesGrid").data("kendoGrid");

        grid.tbody.find("input:checked").closest("tr").each(function (index) {
            var row = $(this);
            var grid = row.closest(".k-grid").data("kendoGrid");
            var dataItem = grid.dataItem(row);
            idArr.push(dataItem.id);
        });
        var _url = '/ItemCodes/Deletes';
        if (idArr.length > 0) {
            if (confirm("Are you sure you want to delete selected Item?")) {
                $.ajax({
                    url: _url,
                    type: 'POST',
                    dataType: 'json',
                    data: { IdList: idArr },
                    success: function (res) {
                        if (res.Code == 200) {
                            $('#ItemCodesGrid').data('kendoGrid').dataSource.read();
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
            toastr.info('Please select at least one Item.', "Validation");
        }
    });

    $(document).on("change", "#IsSerialNumber", function (e) {
        if ($(this).val() == 'Yes') {
            $("#SerialNumber").addClass("srlRequired");
        }
        else {
            $("#SerialNumber").removeClass("srlRequired");
        }
    });
    $(document).on("change", ".ItemDescriptionTitle", function (e) {
        var itemCategory = $("#ItemCategoryId option:selected").text();
        if (itemCategory == 'Employee') {
            $('.ItemDescription').val($('.ItemDescriptionTitle').val());
        }
        else {
            $('.ItemDescription').val($('.ItemDescription').val());
        }
    });

    $(".filter").click(function () {
        $(this).toggleClass("active");
    });


    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
        //var grid = $("#ItemCodesGrid").data("kendoGrid");
        //$(".inner").sortable({
        //    update: function (event, ui) {
        //        var newOrder = new Array();
        //        $("#columname option").each(function () {
        //            newOrder.push($(this).val());
        //        });

        //        var columns = grid.columns;
        //        for (var i = 0; i < columns.length; i++) {
        //            var field = newOrder[i];
        //            $(grid.columns).each(function () {
        //                var c = FindColumnUsingName(field);
        //                if (columns[i].title != field) {
        //                    grid.reorderColumn(i, c);
        //                }
        //            });
        //        }
        //    }
        //});
    });

    // Super Admin All Checkbox Checked/Unchecked
    $(".checkAllJTList").on("click", function () {
        var ele = this;
        var state = $(ele).is(':checked');
        var grid = $('#ItemCodesGrid').data('kendoGrid');
        if (state == true) {
            $('.check-box-inner').prop('checked', true).closest('tr').addClass('k-state-selected');
        }
        else {
            $('.check-box-inner').prop('checked', false).closest('tr').removeClass('k-state-selected');
        }
    });

});
$(document).ready(function () {

    // Initialize validation rules when the document is ready
    InitItemValidation();

    $(document).on("submit", "#formItems", function (e) {
        e.preventDefault(); // Prevent default form submission

        // Validate GL Code selection
        if ($("#ListOfGLCodeBillable").val() && $("#ListOfGLCodeExpense").val()) {
            toastr.error("Please select only one GL Code!", "Error");
            return false;
        }

        // Ensure correct Item Description based on Item Category
        var itemCategory = $("#ItemCategoryId option:selected").text()?.trim() || '';
        if (itemCategory === 'Employee') {
            $('.ItemDescription').val($('.ItemDescriptionTitle').val());
        }

        // Check if form is valid before submission
        if (!$("#formItems").valid()) {
            toastr.warning("Please fill in all required fields correctly.", "Validation Warning");
            return false;
        }

        var form = $(this);
        form.ajaxSubmit({
            beforeSubmit: function () {
                if (!form.valid()) {
                    toastr.warning("Please ensure all required fields are filled.", "Validation Warning");
                    return false;
                }
            },
            success: function (res) {
                if (res.Code === 200) {
                    toastr.success(res.Message, "Success");
                    setTimeout(function () {
                        window.location.href = "Index"; // Redirect after success
                    }, 2000);
                } else {
                    toastr.error(res.Message || "An error occurred while processing.", "Error");
                }
            },
            error: function () {
                toastr.error("Server encountered an error.", "Error");
            }
        });

        return false;
    });
});

/**
 * Initialize jQuery validation rules
 */
function InitItemValidation() {
    $("#formItems").validate({
        ignore: "",
        rules: {
            ItemName: { required: true, maxlength: 50 },
            SerialNumber: { required: true },
            StockedItems: { required: true },
            ItemDescription: { required: true },
            AttachToCustomerRate: { required: true },
            IsTaxable: { required: true },
            GLCodeIdIncome: {
                required: function () {
                    return $("#ListOfGLCodeNonBillable").val() ? false : true;
                }
            },
            GLCodeExpenseNonBillable: {
                required: function () {
                    return $("#ListOfGLCodeBillable").val() ? false : true;
                }
            },
            SerialNumber: { maxlength: 50 },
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


function deleteItemCodeRecord(Id) {
    if (confirm('Are you sure, you want to delete the item(s) ?')) {
        let itemCodes = [];
        itemCodes.push(Id);
        var _url = "/Item/Delete?itemIds=" + itemCodes;
     
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                window.location.href = "/Item/Index";
            },
            error: function (jqXHR) {
                toastr.error("Internal server error", "Error");
            },
            complete: function (jqXHR, status) {
            }
        });
    }
}

function AllDelete() {
    var idSArr = [];
    var grid = $("#ItemGrid").data("kendoGrid");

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
                url: '/Item/AllDelete',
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
        toastr.info("Please select at least one ItemCode.", "Validation");
    }
}
function CommonGridRefresh() {
    $('#ItemGrid').data('kendoGrid').dataSource.read();
}