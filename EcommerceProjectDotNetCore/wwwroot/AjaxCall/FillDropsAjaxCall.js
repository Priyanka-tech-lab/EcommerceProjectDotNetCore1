
//start:- fill subcategory using Api call
// note :- check Controllers folder(File :- FillAllDropController.cs),AjaxCall folder(file :- FillDropAjaxCall.js) in the


//function FillSubCategoryByCategory(CatId)
//{
//    $.ajax({

//        url: '/api/FillAllDrop/' + CatId,
//        method: 'GET',

//        success: function (data) {

//            if (data)
//            {
//                $("#dropSubCategory").empty();
//                var option = `<option value=''>Select SubCategory</option>`;
//                $("#dropSubCategory").append(option);

//                for (var item of data)
//                {
//                    var option = `<option value='${item.value}'>${item.text}</option>`;

//                    $("#dropSubCategory").append(option);

//                }
//            }
//            console.log(data);
//        },
//        error: function (err) {
//            console.log(err);
//        }
//    })
//    console.log(CatId);
//}
//start:- fill subcategory using Api call

// __________________________________________________________ start :- for thirdcategory
//function FillSubCategoryByCategory(CatId) {

//    var SelectedSubCatId = $("#hdnSubCategoryId").val(); // show hiddenfield (id of subcategory)

//    $.ajax({
//        url: '/api/FillAllDrop/' + CatId,
//        method: 'GET',

//        success: function (data) {

//            if (data) {
//                $("#dropSubCategory").empty();
//                var option = `<option value=''>Select SubCategory</option>`;
//                $("#dropSubCategory").append(option);

//                for (var item of data) {

//                    // Note :- if click edit then selected subcategory show in dropdown
//                    var selected = "";
//                    if (SelectedSubCatId && item.value == SelectedSubCatId) {
//                        selected = "selected";
//                    }

//                    // Note :- according select cate fill dropdown with selected value
//                    var option = `<option value='${item.value}' ${selected}>${item.text}</option>`;
//                    $("#dropSubCategory").append(option);
//                }
//            }
//        },
//        error: function (err) {
//            console.log(err);
//        }
//    });
//}


function FillSubCategoryByCategory(CatId) {

    var SelectedSubCatId = $("#hdnSubCategoryId").val();
    var SelectedThirdCatId = $("#hdnThirdCategoryId").val();

    $.ajax({
        url: '/api/FillAllDrop/' + CatId,
        method: 'GET',

        success: function (data) {

            if (data) {
                $("#dropSubCategory").empty();
                $("#dropSubCategory").append(`<option value=''>Select SubCategory</option>`);

                for (var item of data) {

                    var selected = "";
                    if (SelectedSubCatId && item.value == SelectedSubCatId) {
                        selected = "selected";
                    }

                    $("#dropSubCategory").append(
                        `<option value='${item.value}' ${selected}>${item.text}</option>`
                    );
                }

                // note :- : Call ThirdCategory after SubCategory filled
                if (SelectedSubCatId) {
                    FillThirdCategoryBySubCategory(SelectedSubCatId);
                }
            }
        },
        error: function (err) {
            console.log(err);
        }
    });
}



// ___________________________________________________________ end :- for thirdcategory


// ____________________________________________________________ start :- for product
//function FillThirdCategoryBySubCategory(SubCatId)
//{
//    var SelectedSubCatId = $("#hdnSubCategoryId").val(); // show hiddenfield (id of subcategory)
//    var SelectedThirdCatId = $("#hdnThirdCategoryId").val(); // show hiddenfield (id of thirdcategory)

//    $.ajax({

//        url: '/api/FillAllDrop/tcatfill/' + SubCatId,

//            method: 'GET',

//        success: function (data) {
//            debugger
//                if (data)
//                {
//                    $("#dropThirdCategory").empty();
//                    var option = `<option value=''>Select ThirdCategory</option>`;
//                    $("#dropThirdCategory").append(option);

//                    for (var item of data)
//                    {
//                        // Note :- if click edit then selected subcategory show in dropdown
//                        var selected = "";
//                        if (SelectedSubCatId && item.value == SelectedSubCatId) {
//                            selected = "selected";
//                        }

//                        // Note :- according select cate fill dropdown with selected value


//                        var selectedsubcat = ""

//                        if (SelectedThirdCatId && item.value == SelectedThirdCatId ) {
//                            selectedsubcat = "selected";

//                        }


//                        var option = `<option value='${item.value}'>${item.text}</option>`;

//                        $("#dropThirdCategory").append(option);

//                    }
//                }
//                console.log(data);
//            },
//            error: function (err) {
//                console.log(err);
//            }
//        })
//        console.log(SubCatId);


//}

///////////////////////////////////////////////////////////////////////////////////////////////////
//function FillThirdCategoryBySubCategory(SubCatId) {
//    var SelectedThirdCatId = $("#hdnThirdCategoryId").val();

//    $.ajax({
//        url: '/api/FillAllDrop/tcatfill/' + SubCatId,
//        method: 'GET',

//        success: function (data) {

//            if (data) {
//                $("#dropThirdCategory").empty();
//                var option = `<option value=''>Select ThirdCategory</option>`;
//                $("#dropThirdCategory").append(option);

//                for (var item of data) {

//                    var selected = "";
//                    if (SelectedThirdCatId && item.value == SelectedThirdCatId) {
//                        selected = "selected";
//                    }

//                    var option = `<option value='${item.value}' ${selected}>${item.text}</option>`;
//                    $("#dropThirdCategory").append(option);
//                }
//            }
//        },
//        error: function (err) {
//            console.log(err);
//        }
//    });
//}


/////////////////////////////////////////////////////////////////////////////////////////////////


function FillThirdCategoryBySubCategory(SubCatId) {

    var SelectedThirdCatId = $("#hdnThirdCategoryId").val();

    $.ajax({
        url: '/api/FillAllDrop/tcatfill/' + SubCatId,
        method: 'GET',

        success: function (data) {

            if (data) {
                $("#dropThirdCategory").empty();
                $("#dropThirdCategory").append(`<option value=''>Select ThirdCategory</option>`);

                for (var item of data) {

                    var selected = "";
                    if (SelectedThirdCatId && item.value == SelectedThirdCatId) {
                        selected = "selected";
                    }

                    $("#dropThirdCategory").append(
                        `<option value='${item.value}' ${selected}>${item.text}</option>`
                    );
                }
            }
        },
        error: function (err) {
            console.log(err);
        }
    });
}





// ___________________________________________________________ end :- for product


// __________________________________________________________ start :- for City

//function FillStateByCountry(CountryId) {

//    var SelectedStateId = $("#hdnStateId").val(); // show hiddenfield (id of subcategory)

//    $.ajax({
//        url: '/api/FillAllDrop/Cityfill/' + CountryId,
//        method: 'GET',

//        success: function (data) {

//            if (data) {
//                $("#dropState").empty();
//                var option = `<option value=''>Select State</option>`;
//                $("#dropState").append(option);

//                for (var item of data) {

//                    // Note :- if click edit then selected subcategory show in dropdown
//                    var selected = "";
//                    if (SelectedStateId && item.value == SelectedStateId) {
//                        selected = "selected";
//                    }

//                    // Note :- according select cate fill dropdown with selected value
//                    var option = `<option value='${item.value}' ${selected}>${item.text}</option>`;
//                    $("#dropState").append(option);
//                }
//            }
//        },
//        error: function (err) {
//            console.log(err);
//        }
//    });
//}
function FillStateByCountry(CountryId) {

    var SelectedStateId = $("#hdnStateId").val();

    $.ajax({
        url: '/api/FillAllDrop/Cityfill/' + CountryId,
        method: 'GET',

        success: function (data) {

            if (data) {
                $("#dropState").empty();
                $("#dropState").append(`<option value="">Select State</option>`);

                for (var item of data) {

                    var selected = "";
                    if (SelectedStateId && item.value == SelectedStateId) {
                        selected = "selected";
                    }

                    $("#dropState").append(
                        `<option value='${item.value}' ${selected}>${item.text}</option>`
                    );
                }

                // ✅ SAME AS PRODUCT
                if (SelectedStateId) {
                    FillCityByState(SelectedStateId);
                }
            }
        },
        error: function (err) {
            console.log(err);
        }
    });
}


// __________________________________________________________ end :- for city


// ____________________________________________________________ start :- for Area
//function FillCityByState(StateId) {
//    var SelectedStateId = $("#hdnStateId").val(); // show hiddenfield (id of subcategory)


//    $.ajax({
//        url: '/api/FillAllDrop/areafill/' + StateId,
//        method: 'GET',

//        success: function (data) {

//            if (data) {
//                $("#dropCity").empty();

//                var option = `<option value="">Select City</option>`;
//                $("#dropCity").append(option);

//                for (var item of data) {

//                    // Note :- if click edit then selected subcategory show in dropdown
//                    var selected = "";
//                    if (SelectedStateId && item.value == SelectedStateId) {
//                        selected = "selected";
//                    }

//                    var option = `<option value='${item.value}'>${item.text}</option>`;
//                    $("#dropCity").append(option);
//                }
//            }
//        },
//        error: function (err) {
//            console.log(err);
//        }
//    });
//}

//function FillCityByState(StateId) {

//    var SelectedCityId = $("#hdnCityId").val(); // ✅ correct hidden field

//    $.ajax({
//        url: '/api/FillAllDrop/areafill/' + StateId,
//        method: 'GET',

//        success: function (data) {

//            if (data) {
//                $("#dropCity").empty();
//                $("#dropCity").append(`<option value="">Select City</option>`);

//                for (var item of data) {

//                    var selected = "";
//                    if (SelectedCityId && item.value == SelectedCityId) {
//                        selected = "selected";
//                    }

//                    $("#dropCity").append(
//                        `<option value='${item.value}' ${selected}>${item.text}</option>`
//                    );
//                }
//            }
//        },
//        error: function (err) {
//            console.log(err);
//        }
//    });
//}

function FillCityByState(StateId) {

    var SelectedCityId = $("#hdnCityId").val();

    $.ajax({
        url: '/api/FillAllDrop/areafill/' + StateId,
        method: 'GET',

        success: function (data) {

            if (data) {
                $("#dropCity").empty();
                $("#dropCity").append(`<option value="">Select City</option>`);

                for (var item of data) {

                    var selected = "";
                    if (SelectedCityId && item.value == SelectedCityId) {
                        selected = "selected";
                    }

                    $("#dropCity").append(
                        `<option value='${item.value}' ${selected}>${item.text}</option>`
                    );
                }
            }
        },
        error: function (err) {
            console.log(err);
        }
    });
}


// ___________________________________________________________ end :- for Area
