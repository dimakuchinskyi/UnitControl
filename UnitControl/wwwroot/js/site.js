﻿// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Remove default Identity external auth message if present (login/register pages)
(function () {
    function removeIdentityExternalAuthNotice() {
        try {
            var keywords = [
                'There are no external authentication services configured',
                'Use another service to register',
                'Use another service to log in'
            ];

            // Search common containers (sections, divs) and remove those that contain the keywords
            var els = document.querySelectorAll('section, div');
            els.forEach(function (el) {
                var text = (el.textContent || '').trim();
                if (!text) return;
                for (var i = 0; i < keywords.length; i++) {
                    if (text.indexOf(keywords[i]) !== -1) {
                        el.remove();
                        return;
                    }
                }
            });
        }
        catch (e) {
            // ignore
            console && console.warn && console.warn('removeIdentityExternalAuthNotice error', e);
        }
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', removeIdentityExternalAuthNotice);
    } else {
        removeIdentityExternalAuthNotice();
    }
})();

// site.js removed content: Not required because Identity pages were scaffolded and localized to Ukrainian.
// If you need DOM tweaks later, add scripts here.
