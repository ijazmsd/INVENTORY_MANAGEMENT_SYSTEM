$(document).ready()
{
    CategoryDetail_PartialView(0);
}

function InsertUpdateCategory() {
    var categoryID = $('#txtCategoryID').val();
    var categoryName = $('#txtCategoryName').val();
    var status = $('#ddlstatus').val();
    if ($('#txtCategoryName').val() == "") {
        $.notify('Enter Category Name', { position: "top center", className: "warn" });
    }
    else if ($('#ddlstatus').val() == "-1") {
        $.notify('Select Status', { position: "top center", className: "warn" });
    }
    else {
        $.ajax({
            url: "/ManageCategory/AddCategory",
            data: JSON.stringify({
                CategoryID: categoryID,
                CategoryName: categoryName,
                StatusId: status
            }),
            type: "POST",
            dataType: "json",
            async: true,
            cache: false,
            contentType: 'application/json; charset=utf-8'
        }).done(function (data) {
            if (data.Success == true) {
                $("#AddCategory").hide();
                $('.modal-backdrop').remove();
                $response = JSON.parse(data.Response);
                if ($response.pFlag == "1") {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "success" });
                }
                else {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "error" });
                }
            }
            ClearFeilds();
            CategoryDetail_PartialView();
        });
    }
}
function CategoryDetail_PartialView() {
    var Status = 0;
    $.ajax({
        url: "/ManageCategory/CategoryDetail_PartialView",
        data: JSON.stringify({
            StatusID: Status
        }),
        type: "POST",
        dataType: "html",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#CategoryDetail_PartialView').html(data);
    });
    $(document).ajaxStop(function () {
        $('#loading-image').hide();
    });
}

$(document).on('click', '.EditCategory', function (event) {
    console.log("clicked");
    ClearFeilds();
    $('#txtCategoryID').val($(this).attr('data-Categoryid'));
    $('#txtCategoryName').val($(this).attr('data-CategoryName'));
    $('#ddlstatus').val($(this).attr('data-Status-Id'));
});

function ClearFeilds() {
    $('#txtCategoryID').val(0);
    $('#txtCategoryName').val(null);
    $('#ddlstatus').val(-1);
}
