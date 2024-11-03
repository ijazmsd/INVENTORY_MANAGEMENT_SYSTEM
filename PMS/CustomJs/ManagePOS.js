$(document).ready(function () {
    $('.ReturnChange').show();
    SaleDetial_PartialView(0);
})
var TransactionNo = "";

//  **********************Partial Views************************************/

function SaleDetial_PartialView(SaleID) {
    $.ajax({
        url: "/ManagePOS/SaleDetail_PartialView",
        data: JSON.stringify({
            SaleID: SaleID
        }),
        type: "POST",
        dataType: 'html',
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#SaleDetail_PartialView').empty().html(data);
        CategoryList_PartialView();
        CalculateTotal();
    });
}

function CategoryList_PartialView() {
    var StatusID = 0;
    $.ajax({
        url: "/ManagePOS/CategoryList_PartialView",
        data: JSON.stringify({
            StatusID: StatusID
        }),
        type: "POST",
        dataType: "html",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#CategoryList_PartialView').empty().html(data);
        ProductList_PartialView(0);
    });
}

function ProductList_PartialView(CategoryID) {
    if (CategoryID == null || CategoryID == "") {
        CategoryID = 0;
    }
    $.ajax({
        url: "/ManagePOS/ProductList_PartialView",
        data: JSON.stringify({
            CategoryID: CategoryID
        }),
        type: "POST",
        dataType: "html",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#ProductList_PartialView').empty().html(data);
    });
    $(document).ajaxStop(function () {
        $('#loading-image').hide();
    });
}


//  **********************Delete Record************************************/

function delete_record(SaleID) {
    $('#Allsaledetail').modal('hide');
    //$('#pendingdineinsaledetail').modal('hide');
    swal({
        title: "Enter Password!",
        type: "input",
        inputType: "password",
        showCancelButton: true,
        closeOnConfirm: false,
        inputPlaceholder: "Enter Password"
    }, function (inputValue) {
        if (inputValue === false)
            return false;
        if (inputValue === "") {
            swal.showInputError("You need to write password!");
            return false
        }
        if (inputValue === "I88") {
            $.ajax({
                url: "/ManageSale/DeleteRecord",
                data: JSON.stringify({
                    SaleID: SaleID
                }),
                type: "POST",
                dataType: "json",
                contentType: 'application/json; charset=utf-8'
            }).done(function (data) {
                if (data.Success == true) {
                   
                    $response = JSON.parse(data.Response);
                    if ($response.pFlag == "1") {
                        swal('Deleted!', $response.pFlag_Desc, "success");
                    }
                    else {
                        swal('Failed!', $response.pFlag_Desc, "error");
                    }
                }
            });
        }
        else
            swal('Failed!', 'Incorrect Password', "error");
    })
};


//  **********************Add To Cart************************************/
$(document).on('click', '.add_to_cart', function (event) {
    $('.removerow').remove();
    $('#txtProductId').val($(this).attr('data-productid'));
    $('#txtPrice').val($(this).attr('data-price'));
    $('#txtInStock').val($(this).attr('data-InStock'));
    $('#txtProductName').val($(this).attr('data-product_name'));
    var productname = $(this).attr('data-product_name');
    var ProductId = $(this).attr('data-productid');
    var Quantity = 1;
    var Price = parseFloat($(this).attr('data-price'));
    var NetTotal = Quantity * Price;
    var SaleItem = $(this).attr('data-product_name');
    var RowExist = 0;
    var txtSaleDetailQuantity = null;
    var CurrentRow = null;
    //Check if Row Already Exist
    $("#tbl_cart_list tbody tr").each(function (index, element) {
        var detail = $(element).attr('data-productid');
        if ($(element).attr('data-productid') == ProductId) {
            txtSaleDetailQuantity = $(element).find(".SaleDetailQuantity");
            RowExist = 1;
            CurrentRow = element;
        }
    });
    if (RowExist === 1) {
        txtSaleDetailQuantity.val(parseInt(txtSaleDetailQuantity.val()) + 1);
        NetTotal = parseFloat($(CurrentRow).attr('data-Price')) * $(CurrentRow).find('.SaleDetailQuantity').val();
        $(CurrentRow).find('.NetTotal').text(NetTotal);
        $(txtSaleDetailQuantity).trigger("change");
        $(CurrentRow).closest('tr').removeClass('bg-info');
        $(CurrentRow).closest('tr').addClass('SaleDetailRow');
    }
    else {
        $('#tbl_cart_list tbody').append('<tr  class="SaleDetailRow"  data-product_name="' + productname + '" data-productid="' + ProductId + '" data-Price="' + Price + '"><td><a  href="javascript:void(0)"><span class="fa-stack fa-sm RemoveSaleDetailRow" ><i class="fa fa-circle fa-stack-2x delete-product"></i><i class="fa fa-times fa-stack-1x fa-fw fa-inverse"></i></span></a></td><td><span>' + productname + '</span></td><td><span>' + Price + '</span></td><td><div class="nopadding"><a href="javascript:void(0)"><span  class="fa-stack fa-sm decbutton"><i class="fa fa-square fa-stack-2x light-grey"></i><i class="fa fa-minus fa-stack-1x fa-inverse white"></i></span></a><input type="text" id="txtSaleDetailQuantity"  class="form-control SaleDetailQuantity" value="' + Quantity + '" placeholder="0"  maxlength="6"><a href="javascript:void(0)" ><span data-quantity="' + Quantity + '" class="fa-stack fa-sm incbutton"><i class="fa fa-square fa-stack-2x light-grey"></i><i class="fa fa-plus fa-stack-1x fa-inverse white"></i></span></a></div></td><td><span class="subtotal NetTotal">' + NetTotal + '</span></td></tr>');
    }
    if ($('#ItemsNum span,#ItemsNum2 span').text() == "") {
        $('#ItemsNum span,#ItemsNum2 span').text(1);
    }
    else {
        var items = parseInt($('#ItemsNum span').text());
        $('#ItemsNum span,#ItemsNum2 span').text("0");
        var inc = items + 1;
        $('#ItemsNum span,#ItemsNum2 span').text(parseInt(inc));
    }
    CalculateTotal();
});

//*********************************Increase And Decrement Quantity**********************

$(document).on("click", ".incbutton", function () {
    var $button = $(this);
    var oldValue = $button.parent().parent().find("input").val();
    var newVal = parseFloat(oldValue) + 1;
    $button.parent().parent().find("input").val(newVal);
    row = $(this).parents("tr");
    var NetTotal = parseFloat(row.attr('data-Price')) * row.find('.SaleDetailQuantity').val();
    row.find('.NetTotal').text(NetTotal);
    CalculateTotal();
    var items = parseInt($('#ItemsNum span').text());
    $('#ItemsNum span,#ItemsNum2 span').text("");
    var inc = items + 1;
    $('#ItemsNum span,#ItemsNum2 span').text(parseInt(inc));
    $(this).closest('tr').removeClass('bg-info');
    $(this).closest('tr').addClass('SaleDetailRow');
});

$(document).on("click", ".decbutton", function () {
    var $button = $(this);
    var oldValue = $button.parent().parent().find("input").val();
    if (oldValue > 1) {
        var newVal = parseFloat(oldValue) - 1;
    }
    else { newVal = 1; } $button.parent().parent().find("input").val(newVal);
    row = $(this).parents("tr");
    var NetTotal = parseFloat(row.attr('data-Price')) * row.find('.SaleDetailQuantity').val();
    row.find('.NetTotal').text(NetTotal);
    CalculateTotal();
    var items = parseInt($('#ItemsNum span').text());
    $('#ItemsNum span,#ItemsNum2 span').text("");
    if (oldValue > 1) {
        var inc = items - 1;
    }
    else
        var inc = items;
    $('#ItemsNum span,#ItemsNum2 span').text(parseInt(inc));
    var CurrentRow = $(this).parents('tr');
    if (CurrentRow.find('.SaleDetailQuantity').val() > 1) {
        $(this).closest('tr').removeClass('bg-info');
        $(this).closest('tr').addClass('SaleDetailRow');
    }
});

//************************************search sub menu*********************************
$("#searchProd").keyup(function () {
    var filter = $(this).val();
    $("#productList2 #productname").each(function () {
        if ($(this).text().search(new RegExp(filter, "i")) < 0) {
            $(this).parent().parent().parent().hide();
        }
        else {
            $(this).parent().parent().parent().show();
        }
    });
});

//  **********************select menu************************************/

$(document).on("click", ".categories", function () {
    $(this).parent().children().removeClass('selectedGat');
    $(this).addClass('selectedGat');
    var CategoryID = $(this).attr('data-id');
    ProductList_PartialView(CategoryID);
});

//  **********************Calculate menu************************************/
function CalculateTotal() {
    var Total = 0.0;
    $('.NetTotal').each(function (index, element) {
        var NetTotal = $('.NetTotal').val();
        Total = parseFloat($(this).text()) + Total;
    });
    $('#Subtot').text(Total);
    total_change();
}

//********************************* function to calculate a percentage from a number************************************/
function percentage(tot, n) {
    var perc;
    perc = ((parseInt(tot) * (parseInt(n ? n : 0) * 0.01)));
    return perc;
}

// ********************************* change calculations************************************/
$('#Paid').on('keyup', function () {
    var change = -(parseFloat($('#total').text()) - parseFloat($(this).val()));
    if (change < 0) {
        $('#ReturnChange span').text(change.toFixed(3));
        $('#ReturnChange span').addClass("red");
        $('#ReturnChange span').removeClass("light-blue");
    } else {
        $('#ReturnChange span').text(change.toFixed(3));
        $('#ReturnChange span').removeClass("red");
        $('#ReturnChange span').addClass("light-blue");
    }
});
//********************************* function to calculate the total number************************************/

function total_change() {
    var tot;
    if (($('.TAX').val().indexOf('%') == -1) && ($('.Remise').val().indexOf('%') == -1)) {
        tot = parseFloat($('#Subtot').text().replace(/ /g, '')) + parseFloat($('.TAX').val() ? $('.TAX').val() : 0);
        $('#taxValue').text('Rs');
        $('#RemiseValue').text('Rs');
        tot = tot - parseFloat($('.Remise').val() ? $('.Remise').val() : 0);
    } else if (($('.TAX').val().indexOf('%') != -1) && ($('.Remise').val().indexOf('%') == -1)) {
        tot = parseFloat($('#Subtot').text()) + percentage($('#Subtot').text(), $('.TAX').val());
        $('#taxValue').text(percentage($('#Subtot').text(), $('.TAX').val()).toFixed(3) + ' Rs');
        $('#RemiseValue').text('Rs');
        tot = tot - parseFloat($('.Remise').val() ? $('.Remise').val() : 0);
    } else if (($('.TAX').val().indexOf('%') != -1) && ($('.Remise').val().indexOf('%') != -1)) {
        tot = parseFloat($('#Subtot').text()) + percentage($('#Subtot').text(), $('.TAX').val());
        $('#taxValue').text(percentage($('#Subtot').text(), $('.TAX').val()).toFixed(3) + ' Rs');
        tot = tot - percentage($('#Subtot').text(), $('.Remise').val());
        //************changing tofixed(3) into tofixed(0)***********///
        $('#RemiseValue').text(percentage($('#Subtot').text(), $('.Remise').val()).toFixed(0) + ' Rs');
    } else if (($('.TAX').val().indexOf('%') == -1) && ($('.Remise').val().indexOf('%') != -1)) {
        tot = parseFloat($('#Subtot').text()) + parseFloat($('.TAX').val() ? $('.TAX').val() : 1);
        tot = tot - percentage($('#Subtot').text(), $('.Remise').val());
        $('#taxValue').text('Rs');
        $('#RemiseValue').text(percentage($('#Subtot').text(), $('.Remise').val()).toFixed(3) + ' Rs');
    }
   // for floting point like 22.26

    //$('#total').text(tot.toFixed(3));
    ////$('#total').text(Math.round(tot));
    //$('#TotalModal').text('Total ' + tot.toFixed(3) + ' Rs');
    $('#total').text(tot.toFixed(3));
    $('#TotalModal').text('Total ' + tot.toFixed(3) + ' Rs');
}

//*************************Sale Payment Model*****************************//

function SalePaymentModel() {
    

    saleBtn();
    //if ($('.SaleDetailRow').length > 0) {
    //    $.notify("Save the sale first!", { position: "top center", className: 'error' });
    //}
    if ($(".removerow").length != 0) {
       
        $.notify("Select the sale first!", { position: "top center", className: 'error' });
      
    }
    else {
        var SaleType = $('#ddlsaletype :selected').text();
        $('#SaleType span').text(SaleType);
        $('#AddSale').modal('show');
    }
}

//************************* Edit Sale *****************************//

$(document).on('click', '.EditSale', function (event) {
    Clear();
    ClearPrint();
    $('#pendingsaledetail').modal('hide');
    var SaleID = $(this).attr('data-saleid');
    $('#txtSaleId').val($(this).attr('data-saleid'));
    TransactionNo = $(this).attr('data-reciptno');
    $('#ddlsaletype').val($(this).attr('data-saletypeid'));
    $('#ddldeliveryboy').val($(this).attr('data-deliveryboyid'));
    $('#txtTableNo').val($(this).attr('data-tableno'));
    $('#ddlCustomerId').val($(this).attr('data-customerid'));
    $('#txtCustomerName').val($(this).attr('data-takeawaycustomername'));
    $('#txtcustomername').val($(this).attr('data-customername'));

    $('#txtcustomeremail').val($(this).attr('data-customeremail'));
   
    $('#txtcustomeraddress').val($(this).attr('data-customeraddress'));
    $('.TAX').val($(this).attr('data-tax'));
    $('#taxValue').text($(this).attr('data-taxamount'));
    $('.Remise').val($(this).attr('data-discountamount'));
    
    $('#Subtot').text($(this).attr('data-subtotalamount'));
    var totalamount = $(this).attr('data-totalamount');
    $('#TotalModal').text('Total ' + totalamount + ' Rs');
    $('#total').text(totalamount);
    $('#Paid').val($(this).attr('data-paidamount'));
    $('#ReturnChange span').text($(this).attr('data-balance'));
    $('#ItemsNum span,#ItemsNum2 span').text($(this).attr('data-totalitems'));
    SaleDetial_PartialView(SaleID);
});


$(document).on('click', '.EditDineInSale', function (event) {
    Clear();
    ClearPrint();
    ClearKitchenPrint();
    $('#pendingdineinsaledetail').modal('hide');
    var SaleID = $(this).attr('data-saleid');
    $('#txtSaleId').val($(this).attr('data-saleid'));
    TransactionNo = $(this).attr('data-reciptno')
    $('#ddlsaletype').val($(this).attr('data-saletypeid'));
    $('#ddldeliveryboy').val($(this).attr('data-deliveryboyid'));
    $('#txtTableNo').val($(this).attr('data-tableno'));
    $('.TAX').val($(this).attr('data-tax'));
    $('#taxValue').text($(this).attr('data-taxamount'));
    $('.Remise').val($(this).attr('data-discountamount'));
    $('#Subtot').text($(this).attr('data-subtotalamount'));
    var totalamount = $(this).attr('data-totalamount');
    $('#TotalModal').text('Total ' + totalamount + ' Rs');
    $('#total').text(totalamount);
    $('#Paid').val($(this).attr('data-paidamount'));
    $('#ReturnChange span').text($(this).attr('data-balance'));
    $('#ItemsNum span,#ItemsNum2 span').text($(this).attr('data-totalitems'));
    SaleDetial_PartialView(SaleID);
});
//*************************Add Customer*****************************//

function CheckUserExist() {
    var PhoneNo = $('#txtcustomerphone').val();
    $.ajax({
        url: "/POS/CheckUserExist",
        data: JSON.stringify({
            Phone: PhoneNo
        }),
        type: "POST",
        dataType: "json",
        async: true,
        cache: false,
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        if (data.Success == true) {
            $response = JSON.parse(data.Response);
            if ($response != null) {
                $.notify("Record Found", { position: "top center", className: 'success' });
                $('#ddlCustomerId').val($response.customerID);
                $('#txtcustomername').val($response.customerName);
                $('#txtCustomerName').val($response.customerName);
                $('#txtcustomerphone').val($response.phone);
                $('#txtcustomeremail').val($response.email);
                $('#txtcustomerdescription').val($response.description);
                $("#txtcustomeraddress").val($response.address);
            }
            else {
                $.notify("No Record Found", { position: "top center", className: 'error' });
            }
        }
    })
}

function InsertUpdateCustomer() {
    var customerid = $('#ddlCustomerId').val();
    var customername = $('#txtcustomername').val();
    $('#txtCustomerName').val(customername);
    var phone = $('#txtcustomerphone').val();
    var email = $('#txtcustomeremail').val();
    var description = $('#txtcustomerdescription').val();
    var address = $("#txtcustomeraddress").val();
    var status = 0;
    if ($('#txtcustomerphone').val() == "") {
        $.notify('Enter Phone No', { position: "top center", className: "warn" });
    }
    else if ($('#txtcustomername').val() == "") {
        $.notify('Enter Customer Name', { position: "top center", className: "warn" });
    }
    else if ($('#txtcustomeraddress').val() == "") {
        $.notify('Enter Address', { position: "top center", className: "warn" });
    }
    else {
        $.ajax({
            url: "/ManageCustomer/AddCustomer",
            data: JSON.stringify({
                partyID: partyID,
                CustomerName: customername,
                Phone: phone,
                Email: email,
                Description: description,
                Address: address,
                StatusId: status
            }),
            type: "POST",
            dataType: "json",
            async: true,
            cache: false,
            contentType: 'application/json; charset=utf-8'
        }).done(function (data) {
            if (data.Success == true) {
                $("#AddUnit").hide();
                $('.modal-backdrop').remove();
                $response = JSON.parse(data.Response);
                if ($response.pFlag == "1") {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "success" });
                    $('#ddlCustomerId').val($response.customerID);
                    $('#AddCustomer').modal('hide');
                }
                else {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "error" });
                }
            }
        });
    }
}

//*************************Sale Payment*****************************//

function AddSalePayment() {
    var SaleID = $('#txtSaleId').val();
    var Paid = $('#Paid').val();
    var PaidMethodID = $('#paymentMethod').val();
    var Change = $('#ReturnChange span').text();
    var SaleStatusID = 3;
    var SaleType = $('#ddlsaletype :selected').text();
    var currentdate = new Date();
    var TakeAwayCustomerName = $('#txtCustomerName').val();
    var datetime = "" + currentdate.getDate() + "/"
        + (currentdate.getMonth() + 1) + "/"
        + currentdate.getFullYear() + " "
        + currentdate.getHours() + ":"
        + currentdate.getMinutes() + ":"
        + currentdate.getSeconds();
    var Discount = $('.Remise').val();
    var DiscountAmount = $('.Remise').val().indexOf('%') != -1 ? parseFloat($('#RemiseValue').text()) : $('.Remise').val();
    var DeliveryCharges = $('.Delivery').val();
    var Subtotal = $('#Subtot').text();
    var Total = $('#total').text();
    var TotalItems = $('#ItemsNum span').text();
    if ($('.SaleDetailRow').length > 0) {
        $.notify("Save the sale first!", { position: "top center", className: 'error' });
    }
    else if ($('#Paid').val() === "") {
        $('#Paid').css('border-color', 'red');
        $.notify('Please Enter Payed Amount', { position: "top center", className: 'error' });
    }
    else {
        $('#AddSale').modal('hide');
        //swal({
        //    title: "Enter Password!",
        //    type: "input",
        //    inputType: "password",
        //    showCancelButton: true,
        //    closeOnConfirm: false,
        //    inputPlaceholder: "Enter Password"
        //}, function (inputValue) {
        //    if (inputValue === false)
        //        return false;
        //    if (inputValue === "") {
        //        swal.showInputError("You need to write password!");
        //        return false
        //    }
        //    if (inputValue === "I88") {
                $.ajax({
                    url: "/ManagePOS/AddSaleWithPayment",
                    data: JSON.stringify({
                        SaleID: SaleID,
                        PaidAmount: Paid,
                        Change: Change,
                        SaleStatusID: SaleStatusID,
                        PaymentModeID: PaidMethodID,
                    }),
                    type: "POST",
                    dataType: "json",
                    async: true,
                    cache: false,
                    contentType: 'application/json; charset=utf-8'
                }).done(function (data) {
                    if (data.Success == true) {
                        $response = JSON.parse(data.Response);
                        if ($response.pFlag == "1") {
                            $('#PrintSaleNo').text("ReciptNo: " + TransactionNo);
                            $('#SaleTypePrint').text("Sale Type: " + SaleType);
                            $('#SaleDateTime').text("Date: " + datetime);
                            $('#TotalItemPrint').text(TotalItems);
                            $('#DiscountPrint').text(DiscountAmount);
                            $('#DeliveryPrint').text(DeliveryCharges);
                            $('#GrandtotalPrint').text(Total);
                            $('#TotalAmountPrint').text(Subtotal);
                            $('#PaidAmountPrint').text(Paid);
                            $('#ChangePrint').text(Change);
                            $('#CustomerNamePrint').text("Customer Name: " + TakeAwayCustomerName);
                            $('#tbl_cart_list tbody tr').each(function (index, value) {
                                var Quantity = $(this).find('#txtSaleDetailQuantity').val();
                                var Price = $(this).attr('data-Price');
                                var NetTotal = $(this).find(".NetTotal").text();
                                var ItemName = $(this).attr('data-product_name');
                                $('#tableprint tbody').append('<tr><td style="text-align:left;">' + ItemName + '</td><td style="text-align:center;">' + Price + '</td><td style="text-align:center;">' + Quantity + '</td><td style="text-align:center;">' + NetTotal + '</td></tr>');
                                $('#tablekitchenprint tbody').append('<tr><td style="text-align:left;">' + ItemName + '</td><td style="text-align:center;">' + Quantity + '</td></tr></br>');
                            });
                            $('#ticket').modal('show');
                            swal($response.pFlag_Desc, "success");
                            //New code of clear row in table
                            Clear();
                        } else {
                            swal('Failed!', $response.pFlag_Desc, "error");
                        }
                    }
                })
        //    }
        //    else
        //        swal('Failed!', 'Incorrect Password', "error");
        //})
    }
}

//*************************Sale*****************************//
function InsertUpdateParty() {
    var partyID = $('#txtPartyID').val();
    var partyTypeID = $('#ddlPartyTypeID').val();
    var firstName = $('#txtFirstName').val();
    var lastName = $('#txtLastName').val();
    var companyName = $('#txtCompanyName').val();
    var phoneNumber = $('#txtPhoneNumber').val();
    var email = $("#txtEmail").val();
    var partyStatusID = $("#ddlPartyStatus").val();
    var address = $('#txtAddress').val();

    if ($('#txtFirstName').val() == "") {
        $.notify('Enter First Name', { position: "top center", className: "warn" });
    }
    else if ($('#txtLastName').val() == "") {
        $.notify('Enter Last Name', { position: "top center", className: "warn" });
    }
    //else if ($('#txtCompanyName').val() == "") {
    //    $.notify('Enter Company Name', { position: "top center", className: "warn" });
    //}
    else if ($('#txtPhoneNumber').val() == "") {
        $.notify('Enter Phone Number', { position: "top center", className: "warn" });
    }
    else if ($('#txtEmail').val() == "") {
        $.notify('Enter Email', { position: "top center", className: "warn" });
    }
    else if ($('#txtAddress').val() == "") {
        $.notify('Enter Address', { position: "top center", className: "warn" });
    }
    else if ($('#ddlPartyTypeID').val() == "-1") {
        $.notify('Select Party Type', { position: "top center", className: "warn" });
    }
    else if ($('#ddlPartyStatus').val() == "-1") {
        $.notify('Select Party Status', { position: "top center", className: "warn" });
    }
    else {
        $.ajax({
            url: "/ManageSupplier/AddSupplier",
            data: JSON.stringify({
                PartyID: partyID,
                PartyTypeID: partyTypeID,
                FirstName: firstName,
                LastName: lastName,
                PhoneNumber: phoneNumber,
                CompanyName: companyName,
                Email: email,
                Address: address,
                PartyStatusID: partyStatusID

            }),
            type: "POST",
            dataType: "json",
            async: true,
            cache: false,
            contentType: 'application/json; charset=utf-8'
        }).done(function (data) {
            if (data.Success == true) {
                $response = JSON.parse(data.Response);
                if ($response.pFlag == "1") {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "success" });
                    //SupplierDetail_partialview();
                    ClearFeilds();
                }
                else {
                    $.notify($response.pFlag_Desc, { position: "top center", className: "error" });
                }
            }
        });
    }
}
function saleBtn(){
    var WalkinCustomer = "";
    if ($(".removerow").length != 0) {
        $.notify("Select the sale first!", { position: "top center", className: 'error' });
    }
    else {
        $('#AddSale').modal('hide');
        var myobjlist = [];
        var SaleID = $('#txtSaleId').val();
        var SaleTypeID = $('#ddlsaletype').val();
        var partyID = $('#ddlCustomerId').val();
        if ($('#txtCustomerName').val() == null || $('#txtCustomerName').val() == "") {
            WalkinCustomer = "";
        }
        else
            WalkinCustomer = $('#txtCustomerName').val();
        if ($('#txtPartyID').val() == 0)
            partyID = "0";
        else
            partyID = $('#txtPartyID').val();
        var Tax = $('.TAX').val();
        var TaxAmount = $('.TAX').val().indexOf('%') != -1 ? parseFloat($('#taxValue').text()) : $('.TAX').val();
        var currentdate = new Date();
        var datetime = "" + currentdate.getDate() + "/"
            + (currentdate.getMonth() + 1) + "/"
            + currentdate.getFullYear() + " "
            + currentdate.getHours() + ":"
            + currentdate.getMinutes() + ":"
            + currentdate.getSeconds();
        var Discount = $('.Remise').val();
        var DiscountAmount = $('.Remise').val().indexOf('%') != -1 ? parseFloat($('#RemiseValue').text()) : $('.Remise').val();
        var Subtotal = $('#Subtot').text();
        var Total = $('#total').text();
        if ($('#Paid').val() == "") {
            var Paid = "0";
        }
        else
            Paid = $('#Paid').val();
       
       
        var PaidMethod = 3;
        var Change = $('#ReturnChange span').text();
        var SaleStatusID = 7;
        var OrderStatusID = 4;
        var TotalItems = $('#ItemsNum span').text();
        $('#tbl_cart_list tbody tr').each(function (index, value) {
            var ManageSaleDetailList = new Object();
            ManageSaleDetailList.SaleDetailId = $(this).attr('data-saledetailid');
            ManageSaleDetailList.ProductID = $(this).attr('data-productid');
            ManageSaleDetailList.Quantity = $(this).find('#txtSaleDetailQuantity').val();
            ManageSaleDetailList.Price = $(this).attr('data-Price');
            ManageSaleDetailList.NetTotal = $(this).find(".NetTotal").text();
            ManageSaleDetailList.ItemName = $(this).attr('data-product_name');
            myobjlist.push(ManageSaleDetailList);
        });
        $.ajax({
            url: "/ManagePOS/AddSale",
            data: JSON.stringify({
                SaleID: SaleID,
                TotalItems: TotalItems,
                SubTotal: Subtotal,
                Total: Total,
                Discount: Discount,
                DiscountAmount: DiscountAmount,
                PaidAmount: Paid,
                Change: Change,
                partyID: partyID,
                Tax: Tax,
                TaxAmount: TaxAmount,
                OrderStatusID: OrderStatusID,
                SaleStatusID: SaleStatusID,
                PaymentModeID: PaidMethod,
                WalkinCustomer: WalkinCustomer,
                SaleTypeID: SaleTypeID,
                SaleDetailList: myobjlist
            }),
            type: "POST",
            dataType: "json",
            async: true,
            cache: false,
            contentType: 'application/json; charset=utf-8'
        }).done(function (data) {
            if (data.Success == true) {
                $response = JSON.parse(data.Response);
                if ($response[0].pFlag == "1") {
                    $('#txtSaleId').val($response[0].transactionId);
                    TransactionNo = $response[0].transactionNo;
                    $('#KitchenPrintSaleNo').text("ReciptNo: " + TransactionNo);
                    $('#KitchenSaleTypePrint').text("Sale Type: " + SaleType);
                    $('#KitchenSaleDateTime').text("Date: " + datetime);
                    $('#KitchenTotalItemPrint').text(TotalItems);
                    $('#tbl_cart_list tbody tr').each(function (index, value) {
                        $(this).removeClass('SaleDetailRow');
                        $(this).addClass('bg-info');
                    });
                    $.notify($response[0].pFlag_Desc, { position: "top center", className: "success" });
                }
                else {
                    $.notify($response[0].pFlag_Desc, { position: "top center", className: "error" });
                }
            }
        });
    }
}

//*********************************RemoveSaleDetailRow************************************/

$(document).on('click', '.RemoveSaleDetailRow', function (event) {
    var CurrentRow = $(this).parents('tr');
    var SaleDetailID = $(this).attr('data-saledetailid');
    var quantity = CurrentRow.find('.SaleDetailQuantity').val();
    var items = parseInt($('#ItemsNum span').text());
    if (CurrentRow.hasClass('SaleDetailRow') == true) {
        $(CurrentRow).remove();
        if (items > 0) {
            var inc = items - quantity;
        }
        else
            $('#ItemsNum span,#ItemsNum2 span').text("0");
        $('#ItemsNum span,#ItemsNum2 span').text(parseInt(inc));
        var rowCount = $('#tbl_cart_list tbody tr').length;
        if (rowCount == 0) {
            $('#tbl_cart_list tbody').append('<tr class="removerow"><td colspan = "5"><div class="messageVide">Empty List <span>(Select Items)</span></div></td></tr>');
        }
        CalculateTotal();
    }
    else {
        swal({
            title: 'Are you sure ?',
            text: 'You will not be able to recover this Data later!',
            type: "warning",
            showCancelButton: true,
            confirmButtonColor: "#DD6B55",
            confirmButtonText: 'Yes, delete it!',
            closeOnConfirm: false
        },
            function () {
                $.ajax({
                    url: "/POS/CancelSaleDetailRow",
                    data: JSON.stringify({
                        SaleDetailID: SaleDetailID,
                    }),
                    type: "POST",
                    dataType: "json",
                    contentType: 'application/json; charset=utf-8'
                }).done(function (data) {
                    if (data.Success) {
                        $response = JSON.parse(data.Response);
                        if ($response.pFlag === "1") {
                            var SaleID = $('#txtSaleId').val();
                            SaleDetial_PartialView(SaleID);
                            if (items > 0) {
                                var inc = items - quantity;
                            }
                            else
                                $('#ItemsNum span,#ItemsNum2 span').text("0");
                            $('#ItemsNum span,#ItemsNum2 span').text(parseInt(inc));
                            swal($response.pFlag_Desc, 'the data has been clear.', "success");
                        }
                        else {
                            swal('ERROR!', 'An Internal Error', "danger");
                        }
                    }
                });
            });
    }
})

//*************************Others*****************************//

$("#ddlsaletype").change(function () {
    var SaleType = $(this).find('option:selected').text();
});



function DineInSaleDetail() {
    PendingDineInSaleDetail_PartialView();
    $('#pendingdineinsaledetail').modal('show');
}
//  **********************Sale Type Pop Up************************************/

function SaleTypeModel(){
    var saletype = $('#ddlsaletype').val();
    if (saletype === '2') {
        $('#AddCustomer').modal({ show: true });
    }
    if (saletype === '1') {
        $('#AddCustomerName').modal({ show: true });
    }
    if (saletype === '3') {
        $('#AddTableNo').modal({ show: true });
    }
}

function CustomerNameModel() {
    $('#AddCustomerName').modal('hide');
}

function TableNoModel() {
    $('#AddTableNo').modal('hide');
}

//*************************Print*****************************//

function PrintTicket() {
    $('.modal-body').removeAttr('id');
    window.print();
    $('.modal-body').attr('id', 'modal-body');
    Clear();
    ClearPrint();
    ClearKitchenPrint();
}

function PrintBill() {
    if ($('.SaleDetailRow').length > 0) {
        $.notify("Save the sale first!", { position: "top center", className: 'error' });
    }
    else if ($(".removerow").length != 0) {
        $.notify("Select the sale first!", { position: "top center", className: 'error' });
    }
    else {
        var SaleType = $('#ddlsaletype :selected').text();
        var Tax = $('.TAX').val();
        var currentdate = new Date();
        var datetime = "" + currentdate.getDate() + "/"
            + (currentdate.getMonth() + 1) + "/"
            + currentdate.getFullYear() + " "
            + currentdate.getHours() + ":"
            + currentdate.getMinutes() + ":"
            + currentdate.getSeconds();
        var Discount = $('.Remise').val();
        var DiscountAmount = $('.Remise').val().indexOf('%') != -1 ? parseFloat($('#RemiseValue').text()) : $('.Remise').val();

       
        var DeliveryCharges = $('.Delivery').val();
        var Subtotal = $('#Subtot').text();
        var Total = $('#total').text();
        var Change = $('#ReturnChange span').text();
        var TotalItems = $('#ItemsNum span').text();
        var Paid = $('#Paid').val();
        var TakeAwayCustomerName = $('#txtCustomerName').val();
        var PaidMethod = $('#paymentMethod').find('option:selected').val();
        var TaxAmount = $('.TAX').val().indexOf('%') != -1 ? parseFloat($('#taxValue').text()) : $('.TAX').val();
        $('#PrintSaleNo').text("ReciptNo: " + TransactionNo);
        $('#SaleTypePrint').text("Sale Type: " + SaleType);
        $('#SaleDateTime').text("Date: " + datetime);
        $('#TotalItemPrint').text(TotalItems);
        $('#DiscountPrint').text(Discount);
        $('#DeliveryPrint').text(DeliveryCharges);
        $('#GrandtotalPrint').text(Total);
        $('#TotalAmountPrint').text(Subtotal);
        $('#PaidAmountPrint').text(Paid);
        $('#ChangePrint').text(Change);
        if ($('#ddlsaletype').val() == "3") {
            var phone = $('#txtcustomerphone').val();
            var address = $("#txtcustomeraddress").val();
            $('#CustomerPhoneNoPrint').text("Phone #: " + phone);
            $('#CustomerAddressPrint').text("Address: " + address);
        }
        if ($('#ddlsaletype').val() == "2") {
            $('#CustomerNamePrint').text("Customer Name: " + TakeAwayCustomerName);
        }
        $('#tbl_cart_list tbody tr').each(function (index, value) {
            var Quantity = $(this).find('#txtSaleDetailQuantity').val();
            var Price = $(this).attr('data-Price');
            var NetTotal = $(this).find(".NetTotal").text();
            var ItemName = $(this).attr('data-product_name');
            $('#tableprint tbody').append('<tr><td style="text-align:left;">' + ItemName + '</td><td style="text-align:center;">' + Price + '</td><td style="text-align:center;">' + Quantity + '</td><td style="text-align:center;">' + NetTotal + '</td></tr>');
        });
        $('#ticket').modal('show');
    }
}

//**************************************Clear************************************/

function Clear() {
    $('#tbl_cart_list tbody tr').remove();
    $('#txtSaleId').val("0");
    $('#ddlCustomerId').val('0');
    $('#txtCustomerName').val(null);
    $('#txtcustomername').val(null);
    $('#txtcustomerphone').val(null);
    $('#txtcustomeremail').val(null);
    $('#txtcustomerdescription').val(null);
    $("#txtcustomeraddress").val(null);
    $('#Paid').val('0');
    $('#ReturnChange span').text('0');
    $('#ddlsaletype').val('0');
    $('#ddlcustomerSelect').val('1');
    $('.Remise').val('0');
    $('.TAX').val('0%');
    $('#taxValue').text('0');
    $('#total').text('0');
    $('#TotalModal').text("");
    $('#Subtot').text('0.00');
    $('#ItemsNum span, #ItemsNum2 span').text("0");
    $('#tbl_cart_list tbody').append('<tr class="removerow"><td colspan = "5"><div class="messageVide">Empty List <span>(Select Items)</span></div></td></tr>');
}
function ClearPrint() {
    $('#PrintSaleNo').text(null);
    $('#SaleTypePrint').text(null);
    $('#SaleDateTime').text(null);
    $('#CustomerNamePrint').text(null);
    $('#CustomerPhoneNo').text(null);
    $('#CustomerAddress').text(null);
    $('#CustomerPhoneNoPrint').text(null);
    $('#CustomerAddressPrint').text(null);
    $('#TotalItemPrint').text(null);
    $('#DiscountPrint').text(null);
    $('#DeliveryPrint').text(null);
    $('#GrandtotalPrint').text(null);
    $('#TotalAmountPrint').text(null);
    $('#PaidAmountPrint').text(null);
    $('#ChangePrint').text(null);
    $('#tableprint tbody tr').remove();
}


//********************************************Other********************************//
function ViewTodaySaleDetail() {
    TodaySaleDetail_PartialView();
    $('#Todaysaledetail').modal('show');
    $('#viewtodaysaletab').addClass(' p1');
}
function TodaySaleDetail_PartialView() {
    $.ajax({
        url: "/ManagePOS/TodaySaleDetail_PartialView",
        data: JSON.stringify({
        }),
        type: "POST",
        dataType: "html",
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#TodaySaleDetail_PartialView').html(data);
    });
}
function ViewSaleDetail() {
    AllSaleDetail_PartialView();
    $('#Allsaledetail').modal('show');
    $('#viewsaletab').removeClass(' p1');
}
function AllSaleDetail_PartialView() {
    $.ajax({
        url: "/ManagePOS/AllSaleDetail_PartialView",
        data: JSON.stringify({
        }),
        type: "POST",
        dataType: "html",
        async: true,
        cache: false,
       
        contentType: 'application/json; charset=utf-8'
    }).done(function (data) {
        $('#AllSaleDetail_PartialView').html(data);
    });
}


