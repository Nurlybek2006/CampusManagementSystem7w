(() => {
  const root = document.documentElement;
  document.getElementById('themeButton')?.addEventListener('click', () => {
    const theme = root.dataset.theme === 'dark' ? 'light' : 'dark';
    root.dataset.theme = theme;
    localStorage.setItem('campus-theme', theme);
  });
  document.getElementById('menuButton')?.addEventListener('click', () => document.getElementById('sidebar')?.classList.toggle('open'));

  const input = document.querySelector('.image-input');
  const preview = document.getElementById('imagePreview');
  const clear = document.getElementById('clearImage');
  input?.addEventListener('change', () => {
    const file = input.files?.[0];
    if (!file || !preview || !clear) return;
    preview.src = URL.createObjectURL(file);
    preview.hidden = false;
    clear.hidden = false;
  });
  clear?.addEventListener('click', () => {
    input.value = '';
    preview.removeAttribute('src');
    preview.hidden = true;
    clear.hidden = true;
  });
})();
