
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


function FillSubCategoryByCategory(CatId) {

    var SelectedSubCatId = $("#hdnSubCategoryId").val(); // show hiddenfield (id of subcategory)

    $.ajax({
        url: '/api/FillAllDrop/' + CatId,
        method: 'GET',

        success: function (data) {

            if (data) {
                $("#dropSubCategory").empty();
                var option = `<option value=''>Select SubCategory</option>`;
                $("#dropSubCategory").append(option);

                for (var item of data) {

                    // Note :- if click edit then selected subcategory show in dropdown
                    var selected = "";
                    if (SelectedSubCatId && item.value == SelectedSubCatId) {
                        selected = "selected";
                    }

                    // Note :- according select cate fill dropdown with selected value
                    var option = `<option value='${item.value}' ${selected}>${item.text}</option>`;
                    $("#dropSubCategory").append(option);
                }
            }
        },
        error: function (err) {
            console.log(err);
        }
    });
}
