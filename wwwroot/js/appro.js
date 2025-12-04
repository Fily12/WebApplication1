(function(){
    let itemIndex = 0;
    const itemsContainer = document.getElementById('itemsContainer');
    const previewRows = document.getElementById('previewRows');
    const totalEl = document.getElementById('total');
    const addBtn = document.getElementById('addItemBtn');

    addBtn.addEventListener('click', addItemRow);

    function addItemRow(){
        const idx = itemIndex++;
        const wrapper = document.createElement('div');
        wrapper.className = 'form-row align-items-end mt-2';
        wrapper.innerHTML = `
            <div class="col">
                <select name="Items[${idx}].ArticleId" class="form-control article-select">
                    <option value="">Sélectionner un article</option>
                    ${articles.map(a=>`<option value="${a.id}">${a.nom}</option>`).join('')}
                </select>
            </div>
            <div class="col">
                <input name="Items[${idx}].Quantite" type="number" value="1" class="form-control qty" />
            </div>
            <div class="col">
                <input name="Items[${idx}].PrixUnitaire" type="number" value="0" class="form-control price" />
            </div>
            <div class="col-auto">
                <button type="button" class="btn btn-danger removeBtn">Suppr</button>
            </div>
        `;
        itemsContainer.appendChild(wrapper);

        const pr = document.createElement('tr');
        previewRows.appendChild(pr);

        const sel = wrapper.querySelector('.article-select');
        const qty = wrapper.querySelector('.qty');
        const price = wrapper.querySelector('.price');

        function updatePreview(){
            const article = sel.options[sel.selectedIndex]?.text || '-';
            const q = qty.value || 0;
            const p = price.value || 0;
            const m = (q * p).toFixed(2);
            pr.innerHTML = `
                <td>${article}</td><td>${q}</td><td>${p}</td><td>${m}</td>
                <td><button type="button" class="btn btn-sm btn-danger removeBtn2">X</button></td>`;
            recalcTotal();
        }

        pr.addEventListener('click', ()=> {
            wrapper.remove();
            pr.remove();
            recalcTotal();
        });

        sel.addEventListener('change', updatePreview);
        qty.addEventListener('input', updatePreview);
        price.addEventListener('input', updatePreview);

        updatePreview();
    }

    function recalcTotal(){
        let total = 0;
        previewRows.querySelectorAll('tr').forEach(r=>{
            total += parseFloat(r.cells[3].innerText) || 0;
        });
        totalEl.textContent = total.toFixed(2);
    }
})();
