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

function SearchPriceSheet() {
    if (document.getElementById('SearchText').value != null && document.getElementById('SearchText').value.trim() != '') {
        $("#PriceSheetGrid").data("kendoGrid").dataSource.page(1);
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchPriceSheet();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    ClearAllFilters("PriceSheetGrid");
}

function deletePriceSheetRecord(id) {
    if (confirm('Are you sure, you want to delete ?')) {
        var _url = "/TicketCategoryMapping/Delete?Id=" + id;
        $.ajax({
            url: _url,
            success: function (response) {
                toastr.success(response.Message, "Success");
                if ($("#cateId").val() == "") {
                    $('#PriceSheetGrid').data('kendoGrid').dataSource.read();
                } else {
                    ShowAssociatedJobTicketCategory($("#cateId").val(), $("#cateName").val());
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

function AssociatedJobTicketCategory(data) {
    var ItemCategoryName = "";
    if (data != null && data != undefined) {
        if (data.CategoryName != null && data.CategoryName.length > 1)
            if (data.CategoryName.length > 50)
                ItemCategoryName = data.CategoryName.substring(0, 50) + ' <a href="javascript: void (0)" onClick="ShowAssociatedJobTicketCategory(`' + data.JobTicketCategoryId + '`,`' + data.JobTicketCategoryName + '`,`' + data.CategoryName + '`)">...more</a>';
            else
                ItemCategoryName = data.CategoryName;
    }
    return ItemCategoryName;
}

function ShowAssociatedJobTicketCategory(id, name) {

    $("#ViewNote .modal-title .modal-title").text(name + " -Associated Job Ticket Category");
    const tableBody = $('#categoryTable tbody');
    tableBody.empty();
    $("#cateId").val(id);
    $("#cateName").val(name);
    var _url = '/TicketCategoryMapping/GetCategoryList';
    $.ajax({
        url: _url,
        type: 'Get',
        data: { categoryId: id },
        success: function (result) {
            if (result.Code == 200) {
                result.Data.forEach((category, index) => {
                    const row = `<tr>
                    <td>${index + 1}</td>
                    <td>${category.CategoryName}</td>
                </tr>`;
                    //<td><a class='grid-icon cursor-pointer' onclick='Edit(\"${ category.Id}\");' class='k-button k-button-icontext' title='Edit'><i class='far fa-edit'></i></a>
                    //    | <span class='grid-icon text-danger cursor-pointer' title='Delete' onclick='deletePriceSheetRecord(\"${category.Id }\");'><i class='fas fa-trash-alt'></i></span></td>
                    tableBody.append(row);
                });
                $("#ViewNote").modal('show');
            } else {
                toastr.error(res.Message, "Error");
            }
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }



    });
}
function Edit(Id) {
    $("#ViewNote").modal('hide');
    var _url = '/TicketCategoryMapping/Edit';
    $.ajax({
        url: _url,
        type: 'POST',
        data: { priceSheetId: Id },
        success: function (result) {
            $("#addPriceSheet .modal-title").text("Edit Ticket Category Mappin")
            $("#addPriceSheet").modal('show');
            $("#addPriceSheet .modal-body").html(result);
            LoadSelect2();
            initializeCategoryTreeDropdown();
            $(".parent-checkbox").trigger("change");
            updateSelectedCategories();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
}
function updateSelectedCategories() {
    var selected = [];
    $(".child-checkbox:checked, .parent-checkbox:checked").each(function () {
        selected.push($(this).parent().text().trim());
    });

    $("#selectedCategories").text(selected.length > 0 ? selected.join(", ") : "None");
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
    $(document).on("submit", "#formPriceSheet", function (e) {
        debugger;
        if ($('input[type="checkbox"]:checked').length <= 0) {
            toastr.info("Please select at least one category.", "Validation");
        }
        PriceSheetValidation();
        e.preventDefault();
        var form = $(this);
        console.log("Form data:");
        $('input.category-checkbox:checked').each(function () {
            console.log($(this).val(), $(this).attr("name"));
        });
        form.ajaxSubmit({
            beforeSubmit: function (arr, $form, options) {
                if (!form.valid()) {
                    return false;
                }

                // Push standard form inputs
                arr.push({ name: "Id", value: $("#Id").val() });
                arr.push({ name: "JobTicketCategoryId", value: $("#JobTicketCategoryId").val() });

                // Push selected checkboxes
                $('input.category-checkbox:checked').each(function () {
                    const val = $(this).val();
                    if (val) {
                        arr.push({ name: "CategoryIds", value: val });
                    }
                });

                return true;
            },
            success: function (res) {
                if (res.Code == 200) {
                    $("#addPriceSheet").modal('hide');
                    if ($("#cateId").val() == "") {
                        $('#PriceSheetGrid').data('kendoGrid').dataSource.read();
                    } else {
                        ShowAssociatedJobTicketCategory($("#cateId").val(), $("#cateName").val());
                    }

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
    $(".viewModelClose").click(function () {
        $('#PriceSheetGrid').data('kendoGrid').dataSource.read();
    })
    $(document).on("change", "#columname", function (e) {
        var grid = $("#PriceSheetGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();
        if (findValueInArray("Item Category", ColumnName)) {
            grid.showColumn("CategoryName");
        }
        else {
            grid.hideColumn("CategoryName");
        }
        if (findValueInArray("Associated Job Ticket Category", ColumnName)) {
            grid.showColumn("JobTicketCategoryName");
        }
        else {
            grid.hideColumn("JobTicketCategoryName");
        }
    });
    gridLoadHideColumn();
});


function gridLoadHideColumn() {
    var _url = '/TicketCategoryMapping/GetGridColumnDynamic';
    $.ajax({
        url: _url,
        type: "Get",
        dataType: "json",
        traditional: true,
        contentType: "application/json; charset=utf-8",
        success: function (response, Status, xhr) {
            if (response.Code == 200 && response.Data != null) {
                response.Data.forEach(function (item) {
                    var grid = $("#PriceSheetGrid").data("kendoGrid");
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
                var grid = $("#PriceSheetGrid").data("kendoGrid");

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

    var grid = $("#PriceSheetGrid").data("kendoGrid");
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
        var _url = '/TicketCategoryMapping/SaveGridColumnDynamic';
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
//    if (arr != null) {
//        for (var i = 0; i < arr.length; i++) {
//            var name = arr[i];
//            if (name == value) {
//                return true;
//            }
//        }
//        return false;
//    }
//}

$(function () {
    $('#datetimepicker1, #datetimepicker2, #datetimepicker3').datetimepicker({
        format: 'MM/DD/YYYY'
    });
});

$(document).on("click", "#btnCancel", function (e) {
    $("#addPriceSheet").modal('hide');
});

$(document).on("click", "#btnAddNewPriceSheet", function (e) {
    $("#cateId").val("");
    $("#cateName").val("");
    var _url = '/TicketCategoryMapping/AddPriceSheet';
    $.ajax({
        url: _url,
        type: 'POST',
        success: function (result) {
            $("#addPriceSheet").modal('show');
            $("#addPriceSheet .modal-body").html(result);
            setTimeout(function () {
                initializeCategoryTreeDropdown();
            }, 0);

            LoadSelect2();
            updateSelectedCategories();
        },
        error: function (jqXHR) {
        },
        complete: function (jqXHR, status) {
        }
    });
});

function PriceSheetValidation() {
    $("#formPriceSheet").validate({
        rules: {
            CategoryId: { required: true },
            JobTicketCategoryId: { required: true }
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

function ItemCategoryFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/TicketCategoryMapping/ItemCategoryFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function JTCategoryFilter(element) {
    var form = element.closest("form");
    form.find("select").remove();

    element.kendoDropDownList({
        dataTextField: "Text",
        dataValueField: "Text",
        dataSource: {
            transport: {
                read: "/TicketCategoryMapping/JTCategoryFilter"
            }
        },
        optionLabel: "--Select--"
    });
}

function ExportTCatMapAllPages() {
    var request = GetGridDataSourceRequest("PriceSheetGrid");
    var dataSource = $("#PriceSheetGrid").data("kendoGrid").dataSource;
    var totalRecords = dataSource.total();

    // Construct the URL with query string
    var url = '/TicketCategoryMapping/ExportAllAssigned' + '?' + request + "&SearchText=" + $('#SearchText').val();
    if (totalRecords > 0) {
        window.location = url;
    }
    else {
        toastr.error('No record found to export');
    }

    return false;
}

function LoadSelect2() {
    $("#CategoryId").select2({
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
}

function initializeCategoryTreeDropdown() {
    document.querySelectorAll('.dropdown-menu').forEach(function (dropdown) {
        dropdown.addEventListener('click', function (e) {
            e.stopPropagation();
        });
    });

    const treeItems = document.querySelectorAll('.dropdown-menu li');
    treeItems.forEach(function (li) {
        const childUl = li.querySelector('ul');
        const toggle = li.querySelector('.toggle-icon');
        if (childUl && toggle) {
            li.classList.add('collapsed');
            toggle.addEventListener('click', function (e) {
                e.stopPropagation();
                li.classList.toggle('collapsed');
                toggle.textContent = li.classList.contains('collapsed') ? '▶' : '▼';
            });
        }
    });

    // Checkbox sync
    $(document).on("change", ".category-checkbox", function () {
        let isChecked = $(this).prop("checked");
        let currentId = $(this).val();

        // Recursively check/uncheck all children and sub-children
        toggleAllDescendants(currentId, isChecked);

        // Update parent status
        updateParentSelection($(this));
    });

    // Recursive function to select all children/sub-children
    function toggleAllDescendants(parentId, isChecked) {
        let children = $("input[data-parent='" + parentId + "']");
        children.prop("checked", isChecked);
        children.each(function () {
            let childId = $(this).val();
            toggleAllDescendants(childId, isChecked); // recursive call
        });
    }

    function updateParentSelection(childCheckbox) {
        let parentId = childCheckbox.attr("data-parent");
        if (parentId) {
            let parentCheckbox = $("input[value='" + parentId + "']");
            let allSiblings = $("input[data-parent='" + parentId + "']");
            let allChecked = allSiblings.length === allSiblings.filter(":checked").length;
            parentCheckbox.prop("checked", allChecked);
            updateParentSelection(parentCheckbox);
        }
    }

    // Search logic
    const searchInput = document.getElementById("categorySearchInput");
    if (searchInput) {
        searchInput.addEventListener("input", function () {
            const query = this.value.toLowerCase();

            if (!query) {
                // Clear search: show everything and collapse all
                document.querySelectorAll(".dropdown-menu li").forEach(function (li) {
                    li.style.display = "";
                    const childUl = li.querySelector("ul");
                    const toggle = li.querySelector(".toggle-icon");
                    if (childUl && toggle) {
                        li.classList.add("collapsed");
                        toggle.textContent = "▶";
                    }
                });
                return;
            }

            // Apply filter
            document.querySelectorAll(".dropdown-menu li").forEach(function (li) {
                const label = li.innerText.toLowerCase();
                const childUl = li.querySelector('ul');
                const toggle = li.querySelector('.toggle-icon');    

                if (label.includes(query)) {
                    li.style.display = "";
                    showAllParents(li);

                    if (childUl && toggle) {
                        li.classList.remove('collapsed');
                        toggle.textContent = "▼";
                    }
                } else {
                    li.style.display = "none";
                }
            });

            // Restore toggle behavior
            restoreToggleAfterSearch();
        });

        function showAllParents(element) {
            let parent = element.closest("ul");
            while (parent && parent.closest("li")) {
                const parentLi = parent.closest("li");
                parentLi.style.display = "";
                parentLi.classList.remove("collapsed");
                const toggle = parentLi.querySelector('.toggle-icon');
                if (toggle) toggle.textContent = "▼";
                parent = parentLi.closest("ul");
            }
        }

        function restoreToggleAfterSearch() {
            document.querySelectorAll(".dropdown-menu li").forEach(function (li) {
                const childUl = li.querySelector("ul");
                const toggle = li.querySelector(".toggle-icon");

                if (childUl && toggle) {
                    const clone = toggle.cloneNode(true);
                    toggle.parentNode.replaceChild(clone, toggle);

                    clone.addEventListener("click", function (e) {
                        e.stopPropagation();
                        li.classList.toggle("collapsed");
                        clone.textContent = li.classList.contains("collapsed") ? "▶" : "▼";
                    });
                }
            });
        }
    }
}