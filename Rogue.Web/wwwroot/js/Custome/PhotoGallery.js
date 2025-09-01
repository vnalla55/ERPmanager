let selectedFiles = [];
var latitude = 0;
var longitude = 0;
var addre;
const container = $(`#images-container-0`);
const countSpan = $(`#image-count-0`);

$(function () {
    $('.AFENumber').select2({
        placeholder: 'Search AFE/Project',
        allowClear: true,
        ajax: {
            url: '/PhotoGallery/SearchAFE',
            dataType: 'json',
            delay: 250, // Delay to avoid too many requests
            data: function (params) {
                return {
                    afe: params.term,
                    page: params.page || 1
                };
            },
            processResults: function (data) {
                console.log('queryresult', data);
                return {
                    results: data.Data.map(item => ({
                        id: item.Value,
                        text: item.Text
                    })),
                    pagination: {
                        more: data.Data.length === 10
                    }
                };
            },
            cache: true
        },
        minimumInputLength: 2 // start searching after 2 characters
    });

    $('.ServiceItemId').select2({
        placeholder: 'Search Service Item',
        allowClear: true,
        ajax: {
            url: '/PhotoGallery/SearchServiceItem',
            dataType: 'json',
            delay: 250, // Delay to avoid too many requests
            data: function (params) {
                return {
                    serviceItem: params.term,
                    afe: $('.AFENumber').val() ? $('.AFENumber').val().join(',') : '',
                    page: params.page || 1
                };
            },
            processResults: function (data) { 
                return { 
                    results: data.Data.map(item => ({
                        id: item.ItemCodeId,
                        text: item.ItemCodeName,
                        description: item.ItemDescription
                    })),
                    pagination: {
                        more: data.Data.length === 10
                    }}; 
            },
            cache: true
        },
        minimumInputLength: 2 
    });
});

$('.ServiceItemId').on('select2:close', function (e) {
    var data = $(this).select2('data');   // <-- returns array
    if (data && data.length > 0) {
        var selected = data[0];  // <-- first selected item
        console.log("Selected ID:", selected.id);
        console.log("Selected Text:", selected.text);
        console.log("Selected Description:", selected.description);
        $('.ItemDescription').html(selected.description);
    } 

    // show description anywhere you want
  
});

getLocationAndGeocode();

async function getLocationAndGeocode() {
    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(
            async function (position) {
                latitude = position.coords.latitude;
                longitude = position.coords.longitude;
                addre = await reverseGeocode(latitude, longitude);
            },
            async function (error) {
                latitude = 0;
                longitude = 0;
                addre = await reverseGeocode(latitude, longitude);
            }
        );
    } else {
        latitude = 0;
        longitude = 0;
        addre = await reverseGeocode(latitude, longitude);
    }
}


async function reverseGeocode(lat, lng) {
    const url = `https://maps.googleapis.com/maps/api/geocode/json?latlng=${lat},${lng}&key=${googleMapsApiKey}`;
    try {
        if (lat == 0 && lng == 0) {
            return { country: "", state: "", city: "", streetAddress: "" };
        }



        const addressData = localStorage.getItem('addressData');
        if (addressData != null) {
            const { formattedDate, streetAddress, cityStateZip, country } = JSON.parse(addressData);
            return { formattedDate, streetAddress, cityStateZip, country };
        }
        const response = await fetch(url);
        const data = await response.json();

        if (data.status !== "OK" || !data.results || data.results.length === 0) {
            throw new Error("No results found");
        }

        const result = data.results[0];

        const components = result.address_components;

        let country = "", state = "", city = "", postalCode = "", streetNumber = "", route = "";

        components.forEach(component => {
            const { types, long_name } = component;

            if (types.includes("country")) {
                country = long_name;
            } else if (types.includes("administrative_area_level_1")) {
                state = long_name;
            } else if (types.includes("locality")) {
                city = long_name;
            } else if (types.includes("postal_code")) {
                postalCode = long_name;
            } else if (types.includes("street_number")) {
                streetNumber = long_name;
            } else if (types.includes("route")) {
                route = long_name;
            }
        });

        const streetAddress = `${streetNumber} ${route}`.trim();
        const cityStateZip = `${city} ${state} ${postalCode}`.trim();

        const now = new Date();
        const formattedDate = now.toLocaleString("en-US", {
            month: "short",
            day: "numeric",
            year: "numeric",
            hour: "numeric",
            minute: "2-digit",
            second: "2-digit",
            hour12: true
        }).replace(",", "")
            .replace(" AM", "AM").replace(" PM", "PM").replace(",", " at ");
        const finalOutput = `${formattedDate}\n${streetAddress}\n${cityStateZip}\n${country}`;
        console.log(finalOutput);
        const addre = { formattedDate, streetAddress, cityStateZip, country };
        localStorage.setItem('addressData', JSON.stringify(addre));
        return { formattedDate, streetAddress, cityStateZip, country };
    } catch (error) {
        console.error("Geocoding failed:", error);
        return { formattedDate: "", streetAddress: "", cityStateZip: "", country: "" };
    }
}

async function handleImageUpload(fileInput, index, timestamp) {
    var isMobileView = window.innerWidth < 768;

    const $input = $(fileInput);
    const files = fileInput.files; 

    // Loop and preview files, update local session count
    let addedThisSession = 0;
    for (let i = 0; i < files.length; i++) {
        let file = files[i];
        if (!file) continue;
        let fileType = file.type.toLowerCase() || (file.name.endsWith('.heic') ? 'image/heic' : '');
        if (!['image/png', 'image/jpeg', 'image/heic', 'image/heif'].includes(fileType)) {
            toastr.error("Only PNG, JPG, JPEG, HEIC images are allowed.");
            continue;
        }
        if (fileType === 'image/heic' || fileType === 'image/heif') {
            try {
                const convertedBlob = await heic2any({ blob: file, toType: "image/jpeg", quality: 0.9 });
                file = new File([convertedBlob], file.name.replace(/\.\w+$/, '.jpg'), { type: "image/jpeg" });
            } catch (err) {
                toastr.error("HEIC/HEIF conversion failed: " + err.message);
                continue;
            }
        }
        let exists = selectedFiles.some(f =>
            f.name === file.name &&
            f.size === file.size &&
            f.lastModified === file.lastModified
        );

        if (!exists) {
            selectedFiles.push(file);
        }
        addedThisSession++;

        // Preview UI
        const previewURL = URL.createObjectURL(file);
        const createdBy = "N/A";

        const thumb = `
    <div class="img-box ${isMobileView ? 'mtp10' : 'uploaded-img-box'}" style="width: 120px; margin-top:5px;">
        <a href="#" onClick="removeDiv(this, '0')" id="${file.name}" class="closeimg"><i class="fas fa-times"></i></a>
        <div class="file-img" style="min-height: 60px;">
            <div class="d-table-cell align-middle">
                <img class="thumbnail previewImage" src="${previewURL}" alt="${file.name}" style="width: 120px; height: 120px;"
                    data-lat="${latitude || ''}"
                    data-lng="${longitude || ''}"
                    data-crby="${createdBy}"
                    data-cron="${new Date().toLocaleString()}"
                    data-street="${addre?.streetAddress || ''}"
                    data-city-state-zip="${addre?.cityStateZip || ''}"
                    data-country="${addre?.country || ''}"
                    data-timestamp="${addre?.formattedDate || ''}"
                    data-istimestamp="${timestamp}" />
            </div>
        </div>
        <input type="text" class="DisplayName hide" value="${file.name}" placeholder="Enter display name" />
        <input type="text" class="isTimestamp hide" value="${timestamp}" />
    </div>`;

        container.append(thumb);
    }

    // Local uploaded (previewed, not yet saved this session)
    let localPendingUploads = container.find("img.thumbnail").length;
}

async function onImagesSelected(fileInput, index) {
    $("#timestampModal").show();
    $("#yesBtn, #noBtn").off('click');
    $('#yesBtn').on("click", function () {
        handleImageUpload(fileInput, index, "Yes");
        $("#timestampModal").hide();
    });
    $('#noBtn').on("click", function () {
        handleImageUpload(fileInput, index, "No");
        $("#timestampModal").hide();
    });
}

var fdata = new FormData();
$(document).on('click', '.previewImage', function () {
    const fullPreview = document.getElementById('fullPreview');
    const coords = document.getElementById('fullPreviewCoords');
    const imgDiv = document.getElementById('forImg');

    // Clear previous image/address
    imgDiv.innerHTML = "";

    // Get data attributes from clicked image
    const lat = this.getAttribute('data-lat') || 'N/A';
    const lng = this.getAttribute('data-lng') || 'N/A';
    const crby = this.getAttribute('data-crby') || 'N/A';
    const cron = this.getAttribute('data-cron') || 'N/A';
    const country = this.getAttribute('data-country') || 'N/A';
    const cityStateZip = this.getAttribute('data-city-state-zip') || 'N/A';
    const streetAddress = this.getAttribute('data-street') || '';
    const timestamp = this.getAttribute('data-timestamp') || '';
    const isTimestamp = this.getAttribute('data-istimestamp') || '';

    // Create the image element with the original ID
    const img = document.createElement('img');
    img.id = "fullPreviewImage";
    img.src = this.src;
    img.style.width = "100%";
    img.style.height = "620px";
    img.style.display = "block";

    // Create address overlay
    const addressDiv = document.createElement('div');
    addressDiv.id = "addressPreview";
    addressDiv.style.position = "absolute";
    addressDiv.style.top = "10px";
    addressDiv.style.right = "10px";
    addressDiv.style.padding = "5px 10px";
    addressDiv.style.fontSize = "14px";
    addressDiv.style.zIndex = "2";
    addressDiv.style.color = "#ffffff";
    addressDiv.style.textShadow = "0 0 4px black";
    addressDiv.style.lineHeight = "1.5";
    addressDiv.style.whiteSpace = "pre-line";
    addressDiv.style.fontFamily = `"SF Pro Text", -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, Helvetica, Arial, sans-serif`;

    if (country !== 'N/A') {
        if (isTimestamp == "Yes" || isTimestamp == "") {
            addressDiv.innerHTML = `${timestamp}<br/>` +
                (streetAddress ? `${streetAddress}<br/>` : '') +
                `${cityStateZip}<br/>${country}`;
            imgDiv.appendChild(addressDiv);
        }
    }

    imgDiv.appendChild(img);
    if (isTimestamp == "No") {
        coords.innerHTML = `Lat/Long: ${lat}/${lng}&nbsp;&nbsp;CreatedBy: ${crby}&nbsp;`
    } else {
        coords.innerHTML = `Lat/Long: ${lat}/${lng}&nbsp;&nbsp;CreatedBy: ${crby}&nbsp;&nbsp;CreatedOn: ${cron}`;
    }
    fullPreview.style.display = 'flex';
});

$(document).on('click', '.btnSaveGallery', function (e) {
    e.preventDefault();
    console.log('clicked', 'btnSaveGallery');
    submitFormWithLocation(latitude, longitude);
});

function removeDiv(that, Id) {
    const $imgBox = $(that).closest('.img-box');
    //const container = $imgBox.closest('.uploaded-images-list');
    //const index = container.attr('id').replace('images-container-', '');
    //const countSpan = $(`#image-count-${index}`);
    // Remove file from session
    //const fileNameToRemove = that.id;
    //selectedFiles[index] = (selectedFiles[index] || []).filter(f => f.name !== fileNameToRemove);
    $imgBox.remove(); 
 
}


$(document).on('click', '#closePreview', function () {
    document.getElementById('fullPreview').style.display = 'none';
});

function submitFormWithLocation(lat, long) {
    var arr = [];
    var formData = new FormData();

    selectedFiles.forEach(file => {
        formData.append("files", file);
    });

    $(".img-box").each(function (index) {
        let fileName = $(this).find("img.previewImage").attr("alt");
        let displayName = $(this).find(".DisplayName").val(); 
        let isTimeStamp = $(this).find("img.previewImage").attr("data-istimestamp");

        console.log('selectedFiles', selectedFiles.length);

       

        var jobTicketDocumentsViewModels = {
            RowId: index,
            FileName: fileName,
            DisplayName: displayName,
            Latitude: lat,
            Longitude: long,
            CityStateZip: addre?.cityStateZip ?? '',
            Country: addre?.country ?? '',
            FormattedDate: addre?.formattedDate ?? '',
            Street: addre?.streetAddress ?? '',
            IsTimestamp: isTimeStamp,
            DocAFEId: $('#AFENumber').val()[0],
            DocAFENumber: $('#AFENumber').select2('data')[0].text,
            ItemCodeId: $('#ServiceItemId').val()[0],
            ImageBase64: '',
            ImageFullPath: '',
            CreatedBy:''
        };

        arr.push(jobTicketDocumentsViewModels);
    });

    // attach JSON data as a separate field
    formData.append("documentModel", JSON.stringify(arr));

    console.log("arr", arr);

    // send AJAX
    $.ajax({
        url: "/PhotoGallery/UploadJobTicketDocs", 
        type: "POST",
        data: formData,
        contentType: false, // very important for multipart
        processData: false, // prevents jQuery from processing data
        success: function (res) {
            console.log("Upload success:", res);
            window.location.href = '/PhotoLibrary/Index'
        },
        error: function (err) {
            console.error("Upload failed:", err);
        }
    });
}



function updateItem(documentId) {  
        var jobTicketDocumentsViewModels = { 
            ItemCodeId: $('#ServiceItemId').val()[0], 
            DocumentId: documentId
        }; 

    // send AJAX
    $.ajax({
        url: "/PhotoGallery/updateItem",
        type: "POST",
        data: JSON.stringify(jobTicketDocumentsViewModels),
        dataType: 'json',
        contentType: 'application/json; charset=utf-8',
        success: function (res) {
            console.log("Upload success:", res);
            window.location.href = '/PhotoLibrary/Index'
        },
        error: function (err) {
            console.error("Upload failed:", err);
        }
    });
}