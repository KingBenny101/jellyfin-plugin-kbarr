setInterval(function () {
    var page = document.querySelector('#searchPage:not(.hide)');
    var input = page && page.querySelector('#searchTextInput');
    if (!input || !window.ApiClient) return;

    var box = page.querySelector('#kbarrResults');
    if (!box) {
        box = document.createElement('div');
        box.id = 'kbarrResults';
        box.className = 'padded-left padded-right';
        page.appendChild(box);
    }
    
    var seerr = page.querySelector('.jellyseerr-section');
    if (seerr && (box.compareDocumentPosition(seerr) & Node.DOCUMENT_POSITION_PRECEDING)) {
        seerr.parentNode.insertBefore(box, seerr);
    }   

    var term = input.value.trim();
    if (term !== box.dataset.typed) {          // wait until typing stops
        box.dataset.typed = term;
        return;
    }
    if (term === box.dataset.done) return;
    box.dataset.done = term;
    box.textContent = '';
    if (term.length < 3) return;

    function api(type, path, params) {
        return ApiClient.ajax({ type: type, url: ApiClient.getUrl('Kbarr/' + path, params), dataType: 'json' });
    }

    api('GET', 'Search', { q: term }).then(function (results) {
        if (box.dataset.done !== term || !results.length) return;
        box.innerHTML = '<h2 class="sectionTitle">Request from kbarr</h2>';
        results.slice(0, 10).forEach(function (r) {
            var btn = document.createElement('button');
            btn.type = 'button';
            btn.className = 'raised emby-button';
            btn.style.margin = '0 .5em .5em 0';
            btn.textContent = (r.Added ? 'Added: ' : '+ ') + r.Title;
            btn.disabled = r.Added;
            btn.onclick = function () {
                btn.disabled = true;
                api('POST', 'Request', { title: r.Title }).then(
                    function (res) { btn.textContent = res.Message; },
                    function () { btn.disabled = false; });
            };
            box.appendChild(btn);
        });
    }, function () {});
}, 700);