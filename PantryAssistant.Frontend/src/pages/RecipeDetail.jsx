import { useState, useEffect, useMemo } from 'react';
import { useParams, useNavigate, useLocation } from 'react-router-dom';
import Layout from '../components/Layout';
import api from '../api/axios';
import {
  ArrowLeft,
  CheckCircle2,
  XCircle,
  ShoppingCart,
  Clock,
  Users,
  ChefHat,
  Utensils,
} from 'lucide-react';

function formatQty(ing) {
  const qty = ing.quantity ?? ing.amount ?? ing.requiredQuantity;
  if (qty == null) return null;
  const unit = ing.unit ?? ing.measurementUnit ?? '';
  return unit ? `${qty} ${unit}` : String(qty);
}

function cleanStep(text) {
  return text.replace(/^\d+[\.\)]\s*/, '').trim();
}

export default function RecipeDetail() {
  const { id } = useParams();
  const navigate = useNavigate();
  const location = useLocation();

  // Recipe data comes from navigation state (passed by the recipe card link).
  // This avoids needing a GET /api/recipes/{id} endpoint.
  const stateRecipe = location.state?.recipe ?? null;

  const [recipe, setRecipe] = useState(stateRecipe);
  const [pantryItems, setPantryItems] = useState([]);
  const [loading, setLoading] = useState(!stateRecipe);
  const [error, setError] = useState('');

  useEffect(() => {
    // Always fetch pantry for ingredient availability coloring
    api
      .get('/pantry')
      .then((res) => setPantryItems(res.data))
      .catch(() => {});

    if (stateRecipe) {
      // Data already available — nothing more to fetch
      return;
    }

    // Fallback: try individual recipe endpoint (may not exist on all backends)
    api
      .get(`/recipes/${id}`)
      .then((res) => setRecipe(res.data))
      .catch(() =>
        setError(
          'Ovaj recept nije moguće otvoriti direktno. Otvorite ga sa stranice Recepti.'
        )
      )
      .finally(() => setLoading(false));
  }, [id]); // eslint-disable-line react-hooks/exhaustive-deps

  const pantryIds = useMemo(
    () => new Set(pantryItems.map((i) => i.ingredientId).filter((v) => v != null)),
    [pantryItems]
  );
  const pantryNames = useMemo(
    () =>
      new Set(
        pantryItems
          .map((i) => (i.ingredientName || '').toLowerCase().trim())
          .filter(Boolean)
      ),
    [pantryItems]
  );

  const isMissing = (ing) => {
    if (ing.ingredientId != null && pantryIds.has(ing.ingredientId)) return false;
    const name = (ing.ingredientName || ing.name || '').toLowerCase().trim();
    if (name && pantryNames.has(name)) return false;
    return true;
  };

  if (loading) {
    return (
      <Layout>
        <div className="flex flex-col items-center justify-center h-64 gap-4">
          <div className="animate-spin w-10 h-10 border-4 border-green-600 border-t-transparent rounded-full" />
          <p className="text-gray-400 text-sm">Učitavanje recepta...</p>
        </div>
      </Layout>
    );
  }

  if (error || !recipe) {
    return (
      <Layout>
        <button
          onClick={() => navigate(-1)}
          className="flex items-center gap-2 text-gray-400 hover:text-gray-700 transition-colors text-sm font-medium mb-6"
        >
          <ArrowLeft className="w-4 h-4" />
          Nazad
        </button>
        <div className="text-center py-20">
          <ChefHat className="w-14 h-14 mx-auto mb-4 text-gray-200" />
          <p className="text-gray-600 font-medium mb-2">
            {error || 'Recept nije pronađen.'}
          </p>
          <button
            onClick={() => navigate('/recipes')}
            className="mt-4 px-5 py-2.5 bg-green-600 hover:bg-green-700 text-white text-sm font-medium rounded-xl transition-colors"
          >
            Idi na recepte
          </button>
        </div>
      </Layout>
    );
  }

  const ingredients = recipe.ingredients || recipe.recipeIngredients || [];
  const instructions = recipe.instructions || recipe.preparation || recipe.steps || '';
  const missingList = ingredients.filter(isMissing);

  const instructionSteps = instructions
    ? instructions.split(/\n+/).map((s) => s.trim()).filter(Boolean)
    : [];

  return (
    <Layout>
      {/* Back button */}
      <button
        onClick={() => navigate(-1)}
        className="flex items-center gap-2 text-gray-400 hover:text-gray-700 transition-colors text-sm font-medium mb-6"
      >
        <ArrowLeft className="w-4 h-4" />
        Nazad na recepte
      </button>

      {/* Hero card */}
      <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-7 mb-6">
        <div className="flex flex-col sm:flex-row sm:items-start justify-between gap-4">
          <div className="flex-1 min-w-0">
            <h1 className="text-3xl font-bold text-gray-900 leading-tight">{recipe.name}</h1>
            {recipe.description && (
              <p className="text-gray-500 text-base leading-relaxed mt-3 max-w-2xl">
                {recipe.description}
              </p>
            )}
          </div>

          {/* Availability badge */}
          {missingList.length === 0 ? (
            <span className="flex-shrink-0 flex items-center gap-1.5 px-3 py-1.5 bg-green-100 text-green-700 text-sm font-semibold rounded-full self-start">
              <CheckCircle2 className="w-4 h-4" />
              Sve dostupno
            </span>
          ) : (
            <span className="flex-shrink-0 flex items-center gap-1.5 px-3 py-1.5 bg-red-100 text-red-700 text-sm font-semibold rounded-full self-start">
              <ShoppingCart className="w-4 h-4" />
              Nedostaje {missingList.length}{' '}
              {missingList.length === 1 ? 'sastojak' : 'sastojka'}
            </span>
          )}
        </div>

        {/* Metadata row — rendered only when backend provides these fields */}
        {(recipe.servings || recipe.prepTime || recipe.cookTime || recipe.difficulty) && (
          <div className="mt-6 pt-5 border-t border-gray-100 flex flex-wrap gap-6 text-sm text-gray-600">
            {recipe.servings && (
              <div className="flex items-center gap-2">
                <Users className="w-4 h-4 text-green-500" />
                <span>{recipe.servings} {recipe.servings === 1 ? 'porcija' : 'porcije'}</span>
              </div>
            )}
            {recipe.prepTime && (
              <div className="flex items-center gap-2">
                <Utensils className="w-4 h-4 text-green-500" />
                <span>Priprema: {recipe.prepTime} min</span>
              </div>
            )}
            {recipe.cookTime && (
              <div className="flex items-center gap-2">
                <Clock className="w-4 h-4 text-green-500" />
                <span>Kuvanje: {recipe.cookTime} min</span>
              </div>
            )}
            {recipe.difficulty && (
              <div className="flex items-center gap-2">
                <ChefHat className="w-4 h-4 text-green-500" />
                <span>{recipe.difficulty}</span>
              </div>
            )}
          </div>
        )}
      </div>

      {/* Two-column layout: ingredients (left) + instructions (right) */}
      <div className="grid grid-cols-1 lg:grid-cols-5 gap-6">
        {/* Left: Ingredients */}
        <div className="lg:col-span-2">
          <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-6 lg:sticky lg:top-24">
            <h2 className="text-lg font-semibold text-gray-900 mb-4">
              Sastojci{' '}
              <span className="text-gray-400 text-sm font-normal">({ingredients.length})</span>
            </h2>

            {/* Shopping list summary */}
            {missingList.length > 0 && (
              <div className="mb-4 px-3 py-3 bg-red-50 border border-red-100 rounded-xl">
                <p className="text-xs font-semibold text-red-700 mb-2 flex items-center gap-1.5">
                  <ShoppingCart className="w-3.5 h-3.5" />
                  Lista za kupovinu
                </p>
                <ul className="space-y-1">
                  {missingList.map((ing, i) => {
                    const qty = formatQty(ing);
                    return (
                      <li key={i} className="text-xs text-red-600 flex items-center gap-1.5">
                        <span className="w-1 h-1 rounded-full bg-red-400 flex-shrink-0" />
                        {ing.ingredientName || ing.name}
                        {qty && <span className="text-red-400 ml-1">— {qty}</span>}
                      </li>
                    );
                  })}
                </ul>
              </div>
            )}

            {ingredients.length === 0 ? (
              <p className="text-gray-400 text-sm py-4 text-center">Nema podataka o sastojcima</p>
            ) : (
              <ul className="space-y-2">
                {ingredients.map((ing, i) => {
                  const missing_ = isMissing(ing);
                  const qty = formatQty(ing);
                  return (
                    <li
                      key={i}
                      className={`flex items-center gap-3 px-3 py-2.5 rounded-xl ${
                        missing_ ? 'bg-red-50' : 'bg-green-50'
                      }`}
                    >
                      {missing_ ? (
                        <XCircle className="w-4 h-4 text-red-400 flex-shrink-0" />
                      ) : (
                        <CheckCircle2 className="w-4 h-4 text-green-500 flex-shrink-0" />
                      )}
                      <span
                        className={`font-medium text-sm flex-1 ${
                          missing_ ? 'text-red-700' : 'text-green-800'
                        }`}
                      >
                        {ing.ingredientName || ing.name}
                      </span>
                      {qty && (
                        <span
                          className={`text-sm font-medium flex-shrink-0 ${
                            missing_ ? 'text-red-400' : 'text-green-600'
                          }`}
                        >
                          {qty}
                        </span>
                      )}
                    </li>
                  );
                })}
              </ul>
            )}
          </div>
        </div>

        {/* Right: Instructions */}
        <div className="lg:col-span-3">
          <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-6">
            <h2 className="text-lg font-semibold text-gray-900 mb-5">Način pripreme</h2>

            {instructionSteps.length === 0 ? (
              <div className="text-center py-10">
                <ChefHat className="w-12 h-12 mx-auto mb-3 text-gray-200" />
                <p className="text-gray-400 text-sm">Nema uputstava za pripremu</p>
              </div>
            ) : (
              <ol className="space-y-5">
                {instructionSteps.map((step, i) => (
                  <li key={i} className="flex gap-4">
                    <span className="flex-shrink-0 w-8 h-8 bg-green-100 text-green-700 rounded-full flex items-center justify-center text-sm font-bold mt-0.5">
                      {i + 1}
                    </span>
                    <p className="text-gray-600 text-sm leading-relaxed pt-1.5">
                      {cleanStep(step)}
                    </p>
                  </li>
                ))}
              </ol>
            )}
          </div>
        </div>
      </div>
    </Layout>
  );
}
