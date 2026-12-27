// Máscaras leves em JS puro (telefone, CEP, CPF/CNPJ) e confirmação.
(function () {
  const digitos = (v) => v.replace(/\D/g, "");
  function mascaraTelefone(v) {
    v = digitos(v).slice(0, 11);
    if (v.length > 6) return `(${v.slice(0, 2)}) ${v.slice(2, v.length - 4)}-${v.slice(-4)}`;
    if (v.length > 2) return `(${v.slice(0, 2)}) ${v.slice(2)}`;
    return v;
  }
  function mascaraCep(v) {
    v = digitos(v).slice(0, 8);
    return v.length > 5 ? `${v.slice(0, 5)}-${v.slice(5)}` : v;
  }
  function mascaraDocumento(v) {
    v = digitos(v).slice(0, 14);
    if (v.length <= 11) {
      return v.replace(/(\d{3})(\d)/, "$1.$2").replace(/(\d{3})(\d)/, "$1.$2").replace(/(\d{3})(\d{1,2})$/, "$1-$2");
    }
    return v.replace(/(\d{2})(\d)/, "$1.$2").replace(/(\d{3})(\d)/, "$1.$2").replace(/(\d{3})(\d)/, "$1/$2").replace(/(\d{4})(\d{1,2})$/, "$1-$2");
  }
  const mascaras = { telefone: mascaraTelefone, cep: mascaraCep, documento: mascaraDocumento };
  document.querySelectorAll("[data-mascara]").forEach((campo) => {
    const aplicar = mascaras[campo.dataset.mascara];
    if (aplicar) campo.addEventListener("input", () => { campo.value = aplicar(campo.value); });
  });
  document.querySelectorAll("form[data-confirmar]").forEach((form) => {
    form.addEventListener("submit", (e) => {
      if (!window.confirm(form.dataset.confirmar)) e.preventDefault();
    });
  });
})();
