// --- CONFIGURATION ---
const API_BASE_URL = 'https://localhost:7001/api'; // Adaptez si votre API tourne sur un autre port

// --- SÉLECTEURS DOM ---
// Formulaires
const loginForm = document.getElementById('login-form');
const registerForm = document.getElementById('register-form');
const productForm = document.getElementById('product-form');

// Champs de formulaire
const loginUsername = document.getElementById('login-username');
const loginPassword = document.getElementById('login-password');
const registerUsername = document.getElementById('register-username');
const registerPassword = document.getElementById('register-password');
const productIdInput = document.getElementById('product-id');
const productNameInput = document.getElementById('product-name');
const productPriceInput = document.getElementById('product-price');

// Boutons
const logoutButton = document.getElementById('logout-button');
const submitButton = document.getElementById('submit-button');
const cancelButton = document.getElementById('cancel-button');

// Affichage
const userInfo = document.getElementById('user-info');
const productsList = document.getElementById('products-list');
const notification = document.getElementById('notification');
const formTitle = document.getElementById('form-title');

// --- GESTION DE L'ÉTAT ET DU ROUTAGE ---

/**
 * Point d'entrée de l'application.
 * Vérifie si un utilisateur est connecté et affiche la vue appropriée.
 */
function initializeApp() {
    const token = getToken();
    if (token) {
        showProductsView();
    } else {
        showAuthView();
    }
    addEventListeners();
}

/**
 * Affiche la vue de gestion des produits et masque la vue d'authentification.
 * Récupère les éléments du DOM à chaque appel pour garantir leur fraîcheur.
 */
function showProductsView() {
    document.getElementById('auth-view').classList.add('hidden');
    document.getElementById('products-view').classList.remove('hidden');
    fetchProducts();
}

/**
 * Affiche la vue d'authentification et masque la vue des produits.
 * Récupère les éléments du DOM à chaque appel pour garantir leur fraîcheur.
 */
function showAuthView() {
    document.getElementById('products-view').classList.add('hidden');
    document.getElementById('auth-view').classList.remove('hidden');
}

// --- GESTION DU TOKEN JWT ---

/**
 * Récupère le token JWT depuis le localStorage.
 * @returns {string|null} Le token ou null s'il n'existe pas.
 */
function getToken() {
    return localStorage.getItem('jwtToken');
}

/**
 * Sauvegarde le token JWT dans le localStorage.
 * @param {string} token - Le token JWT à sauvegarder.
 */
function saveToken(token) {
    localStorage.setItem('jwtToken', token);
}

/**
 * Supprime le token JWT du localStorage.
 */
function clearToken() {
    localStorage.removeItem('jwtToken');
}

// --- APPELS API ---

/**
 * Fonction générique pour effectuer des appels fetch à l'API.
 * Gère automatiquement l'ajout du header d'authentification.
 * @param {string} endpoint - Le chemin de l'API (ex: '/products').
 * @param {string} method - La méthode HTTP (GET, POST, PUT, DELETE).
 * @param {object|null} body - Le corps de la requête pour POST et PUT.
 * @returns {Promise<Response>} La réponse de l'API.
 */
async function apiFetch(endpoint, method = 'GET', body = null) {
    const headers = new Headers({
        'Content-Type': 'application/json'
    });
    const token = getToken();
    if (token) {
        headers.append('Authorization', `Bearer ${token}`);
    }

    const config = {
        method,
        headers,
    };

    if (body) {
        config.body = JSON.stringify(body);
    }

    return fetch(`${API_BASE_URL}${endpoint}`, config);
}


// --- GESTIONNAIRES D'ÉVÉNEMENTS ---

function addEventListeners() {
    loginForm.addEventListener('submit', handleLogin);
    registerForm.addEventListener('submit', handleRegister);
    logoutButton.addEventListener('click', handleLogout);
    productForm.addEventListener('submit', handleProductSubmit);
    productsList.addEventListener('click', handleTableActions);
    cancelButton.addEventListener('click', resetProductForm);
}

/**
 * Gère la soumission du formulaire de connexion.
 */
async function handleLogin(e) {
    e.preventDefault();
    try {
        const response = await apiFetch('/auth/login', 'POST', {
            username: loginUsername.value,
            password: loginPassword.value
        });

        if (!response.ok) {
            throw new Error('Identifiants incorrects.');
        }

        const data = await response.json();
        saveToken(data.token);
        showProductsView();
        showNotification('Connexion réussie !', 'success');
    } catch (error) {
        showNotification(error.message, 'error');
    }
}

/**
 * Gère la soumission du formulaire d'inscription.
 */
async function handleRegister(e) {
    e.preventDefault();
    try {
        const response = await apiFetch('/auth/register', 'POST', {
            username: registerUsername.value,
            password: registerPassword.value
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(errorText || 'Erreur lors de l\'inscription.');
        }

        showNotification('Inscription réussie ! Vous pouvez maintenant vous connecter.', 'success');
        registerForm.reset();
    } catch (error) {
        showNotification(error.message, 'error');
    }
}

/**
 * Gère la déconnexion de l'utilisateur.
 */
function handleLogout() {
    clearToken();
    showAuthView();
    window.location.reload(); // Simple façon de réinitialiser l'état
}

/**
 * Gère la soumission du formulaire de produit (création ou mise à jour).
 */
async function handleProductSubmit(e) {
    e.preventDefault();
    const id = productIdInput.value;
    const productData = {
        name: productNameInput.value,
        price: parseFloat(productPriceInput.value)
    };

    try {
        const response = id
            ? await apiFetch(`/products/${id}`, 'PUT', productData) // Mise à jour
            : await apiFetch('/products', 'POST', productData);     // Création

        if (!response.ok) {
            // Gérer les erreurs de validation de l'API
            if(response.status === 400){
                const errorData = await response.json();
                const errorMessages = Object.values(errorData.errors).flat().join(' ');
                throw new Error(errorMessages);
            }
            throw new Error('Opération échouée.');
        }

        showNotification(`Produit ${id ? 'mis à jour' : 'ajouté'} avec succès.`, 'success');
        resetProductForm();
        fetchProducts();
    } catch (error) {
        showNotification(error.message, 'error');
    }
}

/**
 * Gère les clics sur les boutons "Modifier" et "Supprimer" dans le tableau.
 */
function handleTableActions(e) {
    const target = e.target;
    const id = target.dataset.id;

    if (target.classList.contains('edit-btn')) {
        handleEditProduct(id);
    } else if (target.classList.contains('delete-btn')) {
        handleDeleteProduct(id);
    }
}

// --- LOGIQUE CRUD POUR LES PRODUITS ---

/**
 * Récupère et affiche la liste des produits.
 */
async function fetchProducts() {
    try {
        const response = await apiFetch('/products');
        if (!response.ok) {
            // Si le token est expiré ou invalide, l'API renverra 401
            if (response.status === 401) {
                handleLogout();
                return;
            }
            throw new Error('Impossible de charger les produits.');
        }
        const products = await response.json();
        renderProducts(products);
    } catch (error) {
        showNotification(error.message, 'error');
    }
}

/**
 * Affiche les produits dans le tableau HTML.
 * @param {Array} products - La liste des produits à afficher.
 */
function renderProducts(products) {
    productsList.innerHTML = ''; // Vide la liste actuelle
    if (products.length === 0) {
        productsList.innerHTML = '<tr><td colspan="3">Aucun produit trouvé.</td></tr>';
        return;
    }
    products.forEach(product => {
        const tr = document.createElement('tr');
        tr.innerHTML = `
            <td>${escapeHTML(product.name)}</td>
            <td>${product.price.toFixed(2)} €</td>
            <td class="actions">
                <button class="edit-btn" data-id="${product.id}">Modifier</button>
                <button class="delete-btn danger" data-id="${product.id}">Supprimer</button>
            </td>
        `;
        productsList.appendChild(tr);
    });
}

/**
 * Prépare le formulaire pour la modification d'un produit.
 */
function handleEditProduct(id) {
    const row = document.querySelector(`button[data-id='${id}']`).closest('tr');
    const name = row.cells[0].textContent;
    const price = parseFloat(row.cells[1].textContent);

    productIdInput.value = id;
    productNameInput.value = name;
    productPriceInput.value = price;

    formTitle.textContent = 'Modifier le Produit';
    submitButton.textContent = 'Mettre à jour';
    cancelButton.classList.remove('hidden');
}

/**
 * Gère la suppression d'un produit après confirmation.
 */
async function handleDeleteProduct(id) {
    if (!confirm('Êtes-vous sûr de vouloir supprimer ce produit ?')) {
        return;
    }

    try {
        const response = await apiFetch(`/products/${id}`, 'DELETE');
        if (!response.ok) {
            // Un rôle non-Admin recevra 403 Forbidden
            if(response.status === 403) {
                 throw new Error("Vous n'avez pas les droits pour supprimer ce produit.");
            }
            throw new Error('La suppression a échoué.');
        }
        showNotification('Produit supprimé avec succès.', 'success');
        fetchProducts(); // Rafraîchit la liste
    } catch (error) {
        showNotification(error.message, 'error');
    }
}

/**
 * Réinitialise le formulaire de produit à son état initial.
 */
function resetProductForm() {
    productForm.reset();
    productIdInput.value = '';
    formTitle.textContent = 'Ajouter un Produit';
    submitButton.textContent = 'Ajouter';
    cancelButton.classList.add('hidden');
}


// --- UTILITAIRES ---

/**
 * Affiche une notification à l'utilisateur.
 * @param {string} message - Le message à afficher.
 * @param {'success'|'error'} type - Le type de notification.
 */
function showNotification(message, type) {
    notification.textContent = message;
    notification.className = type; // Applique la classe 'success' ou 'error'
    notification.classList.remove('hidden');

    setTimeout(() => {
        notification.classList.add('hidden');
    }, 4000); // Masque la notification après 4 secondes
}

/**
 * Échappe les caractères HTML pour prévenir les attaques XSS.
 * @param {string} str - La chaîne à échapper.
 */
function escapeHTML(str) {
    const p = document.createElement('p');
    p.appendChild(document.createTextNode(str));
    return p.innerHTML;
}


// --- DÉMARRAGE DE L'APPLICATION ---
document.addEventListener('DOMContentLoaded', initializeApp);