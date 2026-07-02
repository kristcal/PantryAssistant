import { useState, useEffect, useCallback, useMemo } from 'react';
import { Link } from 'react-router-dom';
import Layout from '../components/Layout';
import api from '../api/axios';
import {
  ChefHat,
  Clock,
  Flame,
  ShoppingCart,
  ChevronDown,
  ChevronUp,
  BookOpen,
  CheckCircle2,
  XCircle,
  ExternalLink,
  AlertTriangle,
} from 'lucide-react';

const TABS = [
  {
    id: 'available',
    label: 'Dostupni',
    icon: ChefHat,
    endpoint: '/recipes/available',
    description: 'Recepti koje možete odmah napraviti sa sastojcima iz frižidera',
    emptyText: 'Dodajte više namirnica u frižider',
    color: 'green',
  },
  {
    id: 'almost',
    label: 'Skoro dostupni',
    icon: Clock,
    endpoint: '/recipes/almost-available?maxMissing=2',
    description: 'Receptima nedostaje samo 1–2 sastojka',
    emptyText: 'Nema recepata koji su skoro dostupni',
    color: 'blue',
  },
  {
    id: 'expiring',
    label: 'Iskoristi pre isteka',
    icon: Flame,
    endpoint: '/recipes/use-expiring?days=3',
    description: 'Recepti koji koriste namirnice čiji rok ističe za 3 dana',
    emptyText: 'Nema namirnica koje uskoro ističu',
    color: 'orange',
  },
];

function formatQty(ing) {
  const qty = ing.quantity ?? ing.amount ?? ing.requiredQuantity;
  if (qty == null) return null;
  const unit = ing.unit ?? ing.measurementUnit ?? '';
  return unit ? `${qty} ${unit}` : String(qty);
}

// Determine ingredient status for styling
function getStatus(ing, { tab, pantryIds, pantryNames, expiringIds, expiringNames }) {
  const showExtras = tab === 'almost' || tab === 'expiring';
  if (!showExtras) return 'normal';

  // Check if in pantry
  const inPantry =
    (ing.ingredientId != null && pantryIds.has(ing.ingredientId)) ||
    pantryNames.has((ing.ingredientName || ing.name || '').toLowerCase().trim());

  if (!inPantry) return 'missing';

  // Check if expiring (only relevant for "expiring" tab)
  if (tab === 'expiring') {
    const isExp =
      (ing.ingredientId != null && expiringIds.has(ing.ingredientId)) ||
      expiringNames.has((ing.ingredientName || ing.name || '').toLowerCase().trim());
    if (isExp) return 'expiring';
  }

  return 'available';
}

const STATUS_STYLE = {
  expiring: {
    li: 'bg-orange-50',
    icon: <AlertTriangle className="w-4 h-4 text-orange-400 flex-shrink-0" />,
    name: 'text-orange-800 font-semibold',
    qty: 'text-orange-500',
    badge: <span className="ml-auto flex-shrink-0 text-xs font-semibold text-orange-600 bg-orange-100 px-1.5 py-0.5 rounded-full">ističe</span>,
  },
  missing: {
    li: 'bg-red-50',
    icon: <XCircle className="w-4 h-4 text-red-400 flex-shrink-0" />,
    name: 'text-red-700 font-medium',
    qty: 'text-red-400',
    badge: <span className="ml-auto flex-shrink-0 text-xs font-semibold text-red-500 bg-red-100 px-1.5 py-0.5 rounded-full">nedostaje</span>,
  },
  available: {
    li: 'bg-green-50',
    icon: <CheckCircle2 className="w-4 h-4 text-green-500 flex-shrink-0" />,
    name: 'text-green-800 font-medium',
    qty: 'text-green-600',
    badge: null,
  },
  normal: {
    li: '',
    icon: <span className="w-1.5 h-1.5 rounded-full bg-green-400 flex-shrink-0 ml-0.5" />,
    name: 'text-gray-700 font-medium',
    qty: 'text-gray-400',
    badge: null,
  },
};

function RecipeCard({ recipe, tab, pantryIds, pantryNames, expiringIds, expiringNames }) {
  const showExtras = tab === 'almost' || tab === 'expiring';
  const [showIngredients, setShowIngredients] = useState(showExtras);
  const [showInstructions, setShowInstructions] = useState(false);

  const ingredients = recipe.ingredients || recipe.recipeIngredients || [];
  const instructions = recipe.instructions || recipe.preparation || recipe.steps || '';

  const ctx = { tab, pantryIds, pantryNames, expiringIds, expiringNames };

  const statuses = ingredients.map((ing) => getStatus(ing, ctx));
  const expiringList = ingredients.filter((_, i) => statuses[i] === 'expiring');
  const missingList = ingredients.filter((_, i) => statuses[i] === 'missing');

  return (
    <div className="bg-white rounded-2xl shadow-sm border border-gray-100 hover:shadow-md transition-all overflow-hidden flex flex-col">
      {/* Header */}
      <div className="p-5">
        <div className="flex items-start justify-between gap-2 mb-2">
          {recipe.id ? (
            <Link
              to={`/recipes/${recipe.id}`}
              state={{ recipe }}
              className="font-semibold text-gray-900 text-base leading-tight hover:text-green-700 transition-colors group flex items-start gap-1"
            >
              {recipe.name}
              <ExternalLink className="w-3.5 h-3.5 mt-0.5 opacity-0 group-hover:opacity-50 transition-opacity flex-shrink-0" />
            </Link>
          ) : (
            <h3 className="font-semibold text-gray-900 text-base leading-tight">{recipe.name}</h3>
          )}

          {/* Badge: expiring count for expiring tab, missing count for almost tab */}
          {tab === 'expiring' && expiringList.length > 0 && (
            <span className="flex-shrink-0 px-2 py-0.5 bg-orange-100 text-orange-700 text-xs font-semibold rounded-full whitespace-nowrap">
              {expiringList.length} {expiringList.length === 1 ? 'ističe' : 'ističu'}
            </span>
          )}
          {tab === 'almost' && missingList.length > 0 && (
            <span className="flex-shrink-0 px-2 py-0.5 bg-red-100 text-red-700 text-xs font-semibold rounded-full whitespace-nowrap">
              -{missingList.length} {missingList.length === 1 ? 'sastojak' : 'sastojka'}
            </span>
          )}
        </div>

        {recipe.description && (
          <p className="text-gray-500 text-sm line-clamp-2">{recipe.description}</p>
        )}

        {/* "Iskoristi što pre" banner — expiring tab */}
        {tab === 'expiring' && expiringList.length > 0 && (
          <div className="mt-3 px-3 py-2 bg-orange-50 border border-orange-100 rounded-xl flex items-start gap-2">
            <Flame className="w-3.5 h-3.5 text-orange-400 flex-shrink-0 mt-0.5" />
            <div>
              <p className="text-xs font-semibold text-orange-700 mb-0.5">Iskoristi što pre:</p>
              <p className="text-xs text-orange-600">
                {expiringList
                  .map((ing) => {
                    const qty = formatQty(ing);
                    return qty
                      ? `${ing.ingredientName || ing.name} (${qty})`
                      : ing.ingredientName || ing.name;
                  })
                  .join(', ')}
              </p>
            </div>
          </div>
        )}

        {/* "Kupiti" banner — almost tab */}
        {tab === 'almost' && missingList.length > 0 && (
          <div className="mt-3 px-3 py-2 bg-red-50 border border-red-100 rounded-xl flex items-start gap-2">
            <ShoppingCart className="w-3.5 h-3.5 text-red-400 flex-shrink-0 mt-0.5" />
            <div>
              <p className="text-xs font-semibold text-red-700 mb-0.5">Kupiti:</p>
              <p className="text-xs text-red-600">
                {missingList
                  .map((ing) => {
                    const qty = formatQty(ing);
                    return qty
                      ? `${ing.ingredientName || ing.name} (${qty})`
                      : ing.ingredientName || ing.name;
                  })
                  .join(', ')}
              </p>
            </div>
          </div>
        )}
      </div>

      {/* Ingredients section */}
      {ingredients.length > 0 && (
        <div className="border-t border-gray-100">
          <button
            onClick={() => setShowIngredients((v) => !v)}
            className="w-full flex items-center justify-between px-5 py-3 text-sm font-medium text-gray-700 hover:bg-gray-50 transition-colors"
          >
            <span className="flex items-center gap-2">
              Sastojci ({ingredients.length})
              {tab === 'expiring' && expiringList.length > 0 && (
                <span className="text-xs text-orange-500 font-normal">
                  • {expiringList.length} pri isteku
                </span>
              )}
              {tab === 'almost' && missingList.length > 0 && (
                <span className="text-xs text-red-500 font-normal">
                  • {missingList.length} nedostaje
                </span>
              )}
            </span>
            {showIngredients ? (
              <ChevronUp className="w-4 h-4 text-gray-400" />
            ) : (
              <ChevronDown className="w-4 h-4 text-gray-400" />
            )}
          </button>

          {showIngredients && (
            <ul className="px-4 pb-4 space-y-1.5">
              {ingredients.map((ing, i) => {
                const status = statuses[i];
                const style = STATUS_STYLE[status];
                const qty = formatQty(ing);
                return (
                  <li
                    key={i}
                    className={`flex items-center gap-2 text-sm px-2 py-1.5 rounded-lg ${style.li}`}
                  >
                    {style.icon}
                    <span className={style.name}>{ing.ingredientName || ing.name}</span>
                    {qty && <span className={`text-sm ${style.qty}`}>— {qty}</span>}
                    {style.badge}
                  </li>
                );
              })}
            </ul>
          )}
        </div>
      )}

      {/* Instructions — only for "almost" and "expiring" tabs */}
      {showExtras && instructions && (
        <div className="border-t border-gray-100">
          <button
            onClick={() => setShowInstructions((v) => !v)}
            className="w-full flex items-center justify-between px-5 py-3 text-sm font-medium text-gray-700 hover:bg-gray-50 transition-colors"
          >
            <span className="flex items-center gap-2">
              <BookOpen className="w-4 h-4 text-green-600" />
              Način pripreme
            </span>
            {showInstructions ? (
              <ChevronUp className="w-4 h-4 text-gray-400" />
            ) : (
              <ChevronDown className="w-4 h-4 text-gray-400" />
            )}
          </button>

          {showInstructions && (
            <div className="px-5 pb-5">
              <p className="text-sm text-gray-600 leading-relaxed whitespace-pre-line">
                {instructions}
              </p>
            </div>
          )}
        </div>
      )}

      {/* Detail page link */}
      {recipe.id && (
        <div className="border-t border-gray-100 px-5 py-3">
          <Link
            to={`/recipes/${recipe.id}`}
            state={{ recipe }}
            className="flex items-center justify-center gap-1.5 text-sm text-green-600 hover:text-green-700 font-medium transition-colors"
          >
            <ExternalLink className="w-3.5 h-3.5" />
            Otvori detalje recepta
          </Link>
        </div>
      )}
    </div>
  );
}

export default function Recipes() {
  const [activeTab, setActiveTab] = useState('available');
  const [data, setData] = useState({});
  const [loading, setLoading] = useState({});
  const [errors, setErrors] = useState({});
  const [pantryItems, setPantryItems] = useState([]);

  // All pantry items → O(1) lookup by ID and name
  const pantryIds = useMemo(
    () => new Set(pantryItems.map((i) => i.ingredientId).filter((v) => v != null)),
    [pantryItems]
  );
  const pantryNames = useMemo(
    () =>
      new Set(
        pantryItems.map((i) => (i.ingredientName || '').toLowerCase().trim()).filter(Boolean)
      ),
    [pantryItems]
  );

  // Pantry items expiring within 3 days → highlighted in "expiring" tab
  const expiringIds = useMemo(() => {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    return new Set(
      pantryItems
        .filter((item) => {
          const raw = item.expirationDate ?? item.expiryDate ?? item.expireDate ?? item.expiry;
          if (!raw || raw.startsWith('0001')) return false;
          const [y, mo, d] = raw.substring(0, 10).split('-').map(Number);
          return Math.ceil((new Date(y, mo - 1, d) - today) / 86400000) <= 3;
        })
        .map((i) => i.ingredientId)
        .filter((v) => v != null)
    );
  }, [pantryItems]);

  const expiringNames = useMemo(() => {
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    return new Set(
      pantryItems
        .filter((item) => {
          const raw = item.expirationDate ?? item.expiryDate ?? item.expireDate ?? item.expiry;
          if (!raw || raw.startsWith('0001')) return false;
          const [y, mo, d] = raw.substring(0, 10).split('-').map(Number);
          return Math.ceil((new Date(y, mo - 1, d) - today) / 86400000) <= 3;
        })
        .map((i) => (i.ingredientName || '').toLowerCase().trim())
        .filter(Boolean)
    );
  }, [pantryItems]);

  const fetchTab = useCallback(
    async (tabId) => {
      if (data[tabId] !== undefined) return;
      setLoading((p) => ({ ...p, [tabId]: true }));
      const tab = TABS.find((t) => t.id === tabId);
      try {
        const res = await api.get(tab.endpoint);
        setData((p) => ({ ...p, [tabId]: res.data }));
      } catch {
        setErrors((p) => ({ ...p, [tabId]: 'Greška pri učitavanju recepata.' }));
      } finally {
        setLoading((p) => ({ ...p, [tabId]: false }));
      }
    },
    [data]
  );

  useEffect(() => {
    TABS.forEach(({ id }) => fetchTab(id));
    api
      .get('/pantry')
      .then((res) => setPantryItems(res.data))
      .catch(() => {});
  }, []);

  const handleTabChange = (tabId) => {
    setActiveTab(tabId);
    fetchTab(tabId);
  };

  const currentTab = TABS.find((t) => t.id === activeTab);
  const currentRecipes = data[activeTab] || [];
  const isLoading = loading[activeTab];
  const hasError = errors[activeTab];

  const tabColors = {
    green: { active: 'bg-green-600 text-white', badge: 'bg-green-100 text-green-700', activeBadge: 'bg-white/20 text-white' },
    blue: { active: 'bg-blue-600 text-white', badge: 'bg-blue-100 text-blue-700', activeBadge: 'bg-white/20 text-white' },
    orange: { active: 'bg-orange-500 text-white', badge: 'bg-orange-100 text-orange-700', activeBadge: 'bg-white/20 text-white' },
  };

  return (
    <Layout>
      <div className="mb-8">
        <h1 className="text-2xl font-bold text-gray-900">Recepti</h1>
        <p className="text-gray-500 mt-1">Otkrijte šta možete da napravite</p>
      </div>

      {/* Tab navigation */}
      <div className="flex gap-2 mb-6 flex-wrap">
        {TABS.map(({ id, label, icon: Icon, color }) => {
          const isActive = activeTab === id;
          const colors = tabColors[color];
          const count = data[id]?.length;
          return (
            <button
              key={id}
              onClick={() => handleTabChange(id)}
              className={`flex items-center gap-2 px-4 py-2.5 rounded-xl text-sm font-medium transition-all border ${
                isActive
                  ? `${colors.active} border-transparent shadow-sm`
                  : 'bg-white border-gray-200 text-gray-600 hover:border-gray-300 hover:bg-gray-50'
              }`}
            >
              <Icon className="w-4 h-4" />
              {label}
              {count !== undefined && (
                <span className={`px-1.5 py-0.5 rounded-full text-xs font-semibold ${isActive ? colors.activeBadge : colors.badge}`}>
                  {count}
                </span>
              )}
            </button>
          );
        })}
      </div>

      {currentTab && <p className="text-gray-400 text-sm mb-6">{currentTab.description}</p>}

      {isLoading && (
        <div className="flex flex-col items-center justify-center h-48 gap-3">
          <div className="animate-spin w-8 h-8 border-4 border-green-600 border-t-transparent rounded-full" />
          <p className="text-sm text-gray-400">Učitavanje recepata...</p>
        </div>
      )}

      {hasError && !isLoading && (
        <div className="p-4 bg-red-50 border border-red-200 rounded-xl text-red-700 text-sm">{hasError}</div>
      )}

      {!isLoading && !hasError && currentRecipes.length === 0 && (
        <div className="text-center py-20">
          <ChefHat className="w-16 h-16 mx-auto mb-4 text-gray-200" />
          <p className="text-lg font-medium text-gray-400">Nema dostupnih recepata</p>
          <p className="text-sm text-gray-300 mt-1">{currentTab?.emptyText}</p>
        </div>
      )}

      {!isLoading && !hasError && currentRecipes.length > 0 && (
        <div className="grid grid-cols-1 md:grid-cols-2 xl:grid-cols-3 gap-5">
          {currentRecipes.map((recipe, i) => (
            <RecipeCard
              key={recipe.id ?? i}
              recipe={recipe}
              tab={activeTab}
              pantryIds={pantryIds}
              pantryNames={pantryNames}
              expiringIds={expiringIds}
              expiringNames={expiringNames}
            />
          ))}
        </div>
      )}
    </Layout>
  );
}
