$(document).ready()
{
    CompanyDetail_PartialView(0);
}

function InsertUpdateCompany() {
    var CompanyId = $('#txtCompanyId').val(); 
    var CompanyName = $('#txtCompanyName').val();
    var Address = $('#txtAddress').val();
    var status = $('#ddlstatus').val();
    if ($('#txtCompanyName').val() == "") {
        $.notify('Enter Company Name', { position: "top center", className: "warn" });
    }
    else if ($('#ddlstatus').val() == "-1") {
        $.notify('Select Status', { position: "top center", className: "warn" });
    }
    else {
        $.ajax({
            url: "/ManageCompanies/AddCompany",
            data: JSON.stringify({
                CompanyId: CompanyId,
                CompanyName: CompanyName,
                Address: Address,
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
            CompanyDetail_PartialView();
        });
    }
}
function CompanyDetail_PartialView() {
    var Status = 0;
    $.ajax({
        url: "/ManageCompanies/CompanyDetail_PartialView",
        data: JSON.stringify({
            StatusID: Status
        }),
        type: "POST",
        dataType: "html",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#CompanyDetail_PartialView').html(data);
    });
    $(document).ajaxStop(function () {
        $('#loading-image').hide();
    });
}

$(document).on('click', '.EditCompnay', function (event) {
    console.log("clicked");
    ClearFeilds();
    $('#txtCompanyId').val($(this).attr('data-CompanyId'));
    $('#txtCompanyName').val($(this).attr('data-CompanyName'));
    $('#txtAddress').val($(this).attr('data-Address'));
    $('#ddlstatus').val($(this).attr('data-Status-Id'));
});

function ClearFeilds() {
    $('#txtCompanyId').val(0); 
    $('#txtCompanyName').val(null);
    $('#txtAddress').val(null);
    $('#ddlstatus').val(-1);
}