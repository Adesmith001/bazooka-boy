mergeInto(LibraryManager.library, {
  BlastReport: function (pointer) {
    window.__blastState = JSON.parse(UTF8ToString(pointer));
    window.render_game_to_text = function () { return JSON.stringify(window.__blastState); };
  }
});
