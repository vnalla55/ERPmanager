function ReadParamTransport() {
    var SearchText = $('#SearchText').val() || '';
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    };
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
    var searchText = $('#SearchText').val();
    if (searchText && searchText.trim() !== '') {
        var grid = $("#PriceSheetGrid").data("kendoGrid");
        if (grid) {
            grid.dataSource.page(1);
        }
    }
}

$("#SearchText").keypress(function (event) {
    if (event.which == 13) {
        SearchPriceSheet();
    }
});

function ClearSearch() {
    $("#SearchText").val('');
    var grid = $("#PriceSheetGrid").data("kendoGrid");
    if (grid) {
        grid.dataSource.filter({});
        grid.dataSource.page(1);
    }
}

function deletePriceSheetRecord(id) {
    if (confirm('Are you sure you want to delete this record?')) {
        var _url = "/TicketCategoryMapping/Delete?Id=" + id;
        $.ajax({
            url: _url,
            type: 'POST',
            data: {
                "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
            },
            success: function (response) {
                if (response.Code === 200) {
                    toastr.success(response.Message || "Record deleted successfully", "Success");
                    var grid = $('#PriceSheetGrid').data('kendoGrid');
                    if (grid) {
                        grid.dataSource.read();
                    }
                    if ($("#cateId").val()) {
                        ShowAssociatedJobTicketCategory($("#cateId").val(), $("#cateName").val());
                    }
                } else {
                    toastr.error(response.Message || "Failed to delete record", "Error");
                }
            },
            error: function (xhr) {
                toastr.error("Internal server error", "Error");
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
    $("#ViewNote .modal-title").text(name + " - Associated Job Ticket Category");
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
                    // <td><a class='grid-icon cursor-pointer' onclick='Edit(\"${ category.Id}\");' class='k-button k-button-icontext' title='Edit'><i class='far fa-edit'></i></a>
                    //     | <span class='grid-icon text-danger cursor-pointer' title='Delete' onclick='deletePriceSheetRecord(\"${category.Id }\");'><i class='fas fa-trash-alt'></i></span></td>
                    tableBody.append(row);
                });
                $("#ViewNote").modal('show');
            } else {
                toastr.error(result.Message, "Error");
            }
        },
        error: function () { },
        complete: function () { }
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
            $("#addPriceSheet .modal-title").text("Edit Ticket Category Mapping");
            $("#addPriceSheet").modal('show');
            $("#addPriceSheet .modal-body").html(result);
            LoadSelect2();
            initializeCategoryTreeDropdown();
            $(".parent-checkbox").trigger("change");
            updateSelectedCategories();
        },
        error: function () { },
        complete: function () { }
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
        if ($("#" + gridName).data("kendoGrid").dataSource.pageSize() != undefined && parseInt($("#" + gridName).data("kendoGrid").dataSource.pageSize()) > 0) {
            $("#" + gridName).data("kendoGrid").dataSource.page(1);
        } else {
            $("#" + gridName).data("kendoGrid").dataSource.read();
        }
    }
}

$(document).ready(function () {
    $(document).on("submit", "#formPriceSheet", function (e) {
        if ($('input[type="checkbox"]:checked').length <= 0) {
            toastr.info("Please select at least one category.", "Validation");
        }
        PriceSheetValidation();
        e.preventDefault();
        var form = $(this);

        $('input.category-checkbox:checked').each(function () {
            // debug log if needed
            // console.log($(this).val(), $(this).attr("name"));
        });

        form.ajaxSubmit({
            beforeSubmit: function (arr, $form) {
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
        $('[data-toggle="tooltip"]').tooltip();
    });

    $(".dropdown-toggle").on("click", function () {
        $(".inner").sortable();
    });

    $(".viewModelClose").click(function () {
        var grid = $('#PriceSheetGrid').data('kendoGrid');
        if (grid) {
            grid.dataSource.read();
        }
    });

    $(document).on("change", "#columname", function () {
        var grid = $("#PriceSheetGrid").data("kendoGrid");
        var ColumnName = $("#columname").val();

        if (findValueInArray("Item Code Name", ColumnName)) {
            grid.showColumn("CategoryName");
        } else {
            grid.hideColumn("CategoryName");
        }

        if (findValueInArray("Associated Job Ticket Category", ColumnName)) {
            grid.showColumn("JobTicketCategoryName");
        } else {
            grid.hideColumn("JobTicketCategoryName");
        }
    });

    gridLoadHideColumn();
});

// Restored utility referenced above
function findValueInArray(value, arr) {
    if (arr != null) {
        for (var i = 0; i < arr.length; i++) {
            if (arr[i] === value) return true;
        }
    }
    return false;
}

function gridLoadHideColumn() {
    // Wait for grid to be initialized
    setTimeout(function() {
        var grid = $("#PriceSheetGrid").data("kendoGrid");
        if (!grid) return;

        var _url = '/TicketCategoryMapping/GetGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "GET",
            dataType: "json",
            success: function (response) {
                if (response.Code === 200 && response.Data) {
                    // Apply column visibility
                    response.Data.forEach(function (item) {
                        try {
                            if (item.IsVisible) {
                                grid.showColumn(item.ColumnName);
                            } else {
                                grid.hideColumn(item.ColumnName);
                            }
                        } catch(e) {
                            console.warn("Column not found: " + item.ColumnName);
                        }
                    });

                    // Reorder columns
                    var newOrder = response.Data;
                    for (var i = 0; i < newOrder.length; i++) {
                        var field = newOrder[i];
                        $(grid.columns).each(function () {
                            if (this.field === field.ColumnName) {
                                try {
                                    grid.reorderColumn(i, this);
                                } catch(e) {
                                    console.warn("Failed to reorder column: " + field.ColumnName);
                                }
                            }
                        });
                    }
                }
            },
            error: function (xhr) {
                console.error("Failed to load grid column settings");
            }
        });
    }, 500);
}

function gridSaveColumn() {
    var grid = $("#PriceSheetGrid").data("kendoGrid");
    var columns = grid.columns;

    var arr = [];
    var i = 0;
    $(".inner li").each(function () {
        var data = {};
        i++;
        let obj = columns.find(x => x.title === $(this).find('span').text());

        data.ColumnName = obj.field;
        data.DisplayName = $(this).find('span').text();
        data.IsVisible = $(this).hasClass('selected');
        data.SortOrder = i;
        arr.push(data);
    });

    if (arr.length > 0) {
        var _url = '/TicketCategoryMapping/SaveGridColumnDynamic';
        $.ajax({
            url: _url,
            type: "POST",
            data: { columnList: arr },
            success: function (response) {
                if (response.Code == 200) {
                    toastr.success("Grid Column save sucessfully.", "Success");
                    location.reload();
                } else {
                    toastr.error("some error accured.", "Error");
                }
            },
            error: function () { }
        });
    } else {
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

$(document).on("click", "#btnCancel", function () {
    $("#addPriceSheet").modal('hide');
});

$(document).on("click", "#btnAddNewPriceSheet", function () {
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
        error: function () { },
        complete: function () { }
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
            toggleAllDescendants(childId, isChecked);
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
    } // closes: if (searchInput)
} // closes: initializeCategoryTreeDropdown

// Functions for uncategorized items management
function ReadUncategorizedParamTransport() {
    var SearchText = $('#UncategorizedSearchText').val() || $('#SearchText').val() || '';
    return {
        SearchText: SearchText,
        "__RequestVerificationToken": $('input[name=__RequestVerificationToken]').val()
    };
}

function onUncategorizedGridSelectionChange() {
    var grid = $("#UncategorizedItemsGrid").data("kendoGrid");
    if (!grid) return;

    var selectedRows = grid.select();
    var btnBulkAssign = $("#btnBulkAssign");

    if (selectedRows.length > 0) {
        btnBulkAssign.prop("disabled", false);
        btnBulkAssign.html('<i class="fas fa-layer-group"></i> Bulk Assign Category (' + selectedRows.length + ')');
    } else {
        btnBulkAssign.prop("disabled", true);
        btnBulkAssign.html('<i class="fas fa-layer-group"></i> Bulk Assign Category');
    }
}

function loadUncategorizedItemsCount() {
    $.ajax({
        url: '/TicketCategoryMapping/GetUncategorizedItems',
        type: 'POST',
        data: JSON.stringify({
            searchText: '',
            request: { page: 1, pageSize: 1 }
        }),
        contentType: 'application/json; charset=utf-8',
        success: function (response) {
            if (response && response.Total !== undefined) {
                $("#uncategorizedCount").text(response.Total);
            }
        },
        error: function () {
            $("#uncategorizedCount").text("?");
        }
    });
}

// Ensure the count loads on page load
$(document).ready(function () {
    loadUncategorizedItemsCount();

    // Tab change handler - refresh grids when switching tabs
    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        var target = $(e.target).attr("href");

        if (target === "#uncategorized-items") {
            setTimeout(function() {
                var uncategorizedGrid = $("#UncategorizedItemsGrid").data("kendoGrid");
                if (uncategorizedGrid) {
                    uncategorizedGrid.dataSource.read();
                    uncategorizedGrid.refresh();
                    // Resize grid to fit container
                    uncategorizedGrid.resize();
                }
                loadUncategorizedItemsCount();
            }, 100);
        } else if (target === "#category-mapping") {
            setTimeout(function() {
                var mappingGrid = $("#PriceSheetGrid").data("kendoGrid");
                if (mappingGrid) {
                    mappingGrid.dataSource.read();
                    mappingGrid.refresh();
                    // Resize grid to fit container
                    mappingGrid.resize();
                }
            }, 100);
        }
    });

    // Bulk assign button click handler
    $("#btnBulkAssign").on("click", function () {
        var grid = $("#UncategorizedItemsGrid").data("kendoGrid");
        var selectedRows = grid.select();

        if (selectedRows.length === 0) {
            toastr.warning("Please select at least one item to assign.", "Validation");
            return;
        }

        $.ajax({
            url: '/TicketCategoryMapping/BulkAssignModal',
            type: 'GET',
            success: function (result) {
                $("#bulkAssignModal .modal-body").html(result);
                $("#bulkAssignModal").modal('show');
            },
            error: function () {
                toastr.error("Failed to load bulk assignment form.", "Error");
            }
        });
    });
});
