document.addEventListener("DOMContentLoaded", function () {
    const mainCat = document.getElementById("MainCategory");
    const subCat = document.getElementById("SubCategory");
    const productType = document.getElementById("ProductType");

    mainCat.addEventListener("change", function () {
        const categoryId = this.value;
        subCat.innerHTML = '<option value="">-- Select Sub Category --</option>';
        productType.innerHTML = '<option value="">-- Select Product Type --</option>';

        if (categoryId) {
            fetch(`/ProductAdd/GetSubCategories?categoryId=${categoryId}`)
                .then(res => res.json())
                .then(data => {
                    data.forEach(sc => {
                        const option = document.createElement("option");
                        option.value = sc.subCategoryId;
                        option.text = sc.subCategoryName;
                        subCat.appendChild(option);
                    });
                });
        }
    });

    subCat.addEventListener("change", function () {
        const subCategoryId = this.value;
        productType.innerHTML = '<option value="">-- Select Product Type --</option>';

        if (subCategoryId) {
            fetch(`/ProductAdd/GetProductTypes?subCategoryId=${subCategoryId}`)
                .then(res => res.json())
                .then(data => {
                    data.forEach(pt => {
                        const option = document.createElement("option");
                        option.value = pt.typeId;
                        option.text = pt.typeName;
                        productType.appendChild(option);
                    });
                });
        }
    });
});