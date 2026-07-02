import { useState, useEffect } from 'react';
import { Link } from 'react-router-dom';
import Layout from '../components/Layout';
import api from '../api/axios';
import { ChefHat, AlertTriangle, Clock, ArrowRight } from 'lucide-react';

// Tries common backend field name variants
function getItemExpiryDate(item) {
  const raw = item.expirationDate ?? item.expiryDate ?? item.expireDate ?? item.expiry ?? null;
  if (!raw || raw.startsWith('0001')) return null;
  return raw;
}

function getDaysUntilExpiry(dateString) {
  if (!dateString) return null;
  const [y, m, d] = dateString.substring(0, 10).split('-').map(Number);
  const expiry = new Date(y, m - 1, d);
  const today = new Date();
  today.setHours(0, 0, 0, 0);
  return Math.ceil((expiry - today) / 86400000);
}

// Scale tailored to the /pantry/expiring endpoint (returns items within 3 days)
function ExpiryTag({ days }) {
  if (days === null) return null;
  if (days <= 0)
    return (
      <span className="px-2.5 py-1 rounded-full text-xs font-semibold bg-red-100 text-red-700 whitespace-nowrap">
        Isteklo
      </span>
    );
  if (days === 1)
    return (
      <span className="px-2.5 py-1 rounded-full text-xs font-semibold bg-red-100 text-red-700 whitespace-nowrap">
        Ističe za 1 dan
      </span>
    );
  if (days === 2)
    return (
      <span className="px-2.5 py-1 rounded-full text-xs font-semibold bg-yellow-100 text-yellow-700 whitespace-nowrap">
        Ističe za 2 dana
      </span>
    );
  return (
    <span className="px-2.5 py-1 rounded-full text-xs font-semibold bg-yellow-100 text-yellow-700 whitespace-nowrap">
      Ističe za {days} dana
    </span>
  );
}

function StatCard({ icon: Icon, value, title, subtitle, gradient }) {
  return (
    <div className={`${gradient} rounded-2xl p-6 text-white shadow-lg`}>
      <div className="flex items-start justify-between mb-4">
        <Icon className="w-8 h-8 opacity-80" />
        <span className="text-5xl font-bold leading-none">{value}</span>
      </div>
      <h3 className="font-semibold text-lg leading-tight">{title}</h3>
      <p className="text-sm mt-1 opacity-80">{subtitle}</p>
    </div>
  );
}

export default function Dashboard() {
  const [recipes, setRecipes] = useState([]);
  const [expiring, setExpiring] = useState([]);
  const [almostAvailable, setAlmostAvailable] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchAll = async () => {
      try {
        const [recipesRes, expiringRes, almostRes] = await Promise.all([
          api.get('/recipes/available'),
          api.get('/pantry/expiring'),
          api.get('/recipes/almost-available?maxMissing=2'),
        ]);
        setRecipes(recipesRes.data);
        setExpiring(expiringRes.data);
        setAlmostAvailable(almostRes.data);
      } catch {
        setError('Greška pri učitavanju podataka. Proverite da li API radi.');
      } finally {
        setLoading(false);
      }
    };
    fetchAll();
  }, []);

  if (loading) {
    return (
      <Layout>
        <div className="flex flex-col items-center justify-center h-64 gap-4">
          <div className="animate-spin w-10 h-10 border-4 border-green-600 border-t-transparent rounded-full" />
          <p className="text-gray-400 text-sm">Učitavanje...</p>
        </div>
      </Layout>
    );
  }

  return (
    <Layout>
      <div className="mb-8">
        <h1 className="text-2xl font-bold text-gray-900">Dashboard</h1>
        <p className="text-gray-500 mt-1">Pregled stanja vaše kuhinje</p>
      </div>

      {error && (
        <div className="mb-6 p-4 bg-red-50 border border-red-200 rounded-xl text-red-700 text-sm">
          {error}
        </div>
      )}

      {/* Stat Cards */}
      <div className="grid grid-cols-1 md:grid-cols-3 gap-5 mb-8">
        <StatCard
          icon={ChefHat}
          value={recipes.length}
          title="Mogu da skuvam"
          subtitle="dostupnih recepata"
          gradient="bg-gradient-to-br from-green-500 to-emerald-600"
        />
        <StatCard
          icon={AlertTriangle}
          value={expiring.length}
          title="Ističe uskoro"
          subtitle="namirnica treba iskoristiti"
          gradient="bg-gradient-to-br from-orange-400 to-red-500"
        />
        <StatCard
          icon={Clock}
          value={almostAvailable.length}
          title="Skoro dostupno"
          subtitle="receptima nedostaje 1–2 sastojka"
          gradient="bg-gradient-to-br from-blue-500 to-indigo-600"
        />
      </div>

      {/* Detail Panels */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Expiring items */}
        <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-6">
          <div className="flex items-center justify-between mb-5">
            <h2 className="text-base font-semibold text-gray-900 flex items-center gap-2">
              <AlertTriangle className="w-4 h-4 text-orange-500" />
              Namirnice koje ističu
            </h2>
            <Link to="/pantry" className="flex items-center gap-1 text-sm text-green-600 hover:text-green-700 font-medium">
              Frižider <ArrowRight className="w-3 h-3" />
            </Link>
          </div>

          {expiring.length === 0 ? (
            <div className="text-center py-8">
              <p className="text-3xl mb-2">🎉</p>
              <p className="text-gray-400 text-sm">Nema namirnica koje uskoro ističu</p>
            </div>
          ) : (
            <div className="space-y-2">
              {expiring.slice(0, 7).map((item, i) => {
                const expiryDate = getItemExpiryDate(item);
                const days = getDaysUntilExpiry(expiryDate);
                return (
                  <div
                    key={item.id || i}
                    className={`flex items-center justify-between px-3 py-2.5 rounded-xl transition-colors ${
                      days !== null && days <= 1
                        ? 'bg-red-50 hover:bg-red-100'
                        : 'bg-yellow-50 hover:bg-yellow-100'
                    }`}
                  >
                    <div>
                      <p className="text-sm font-medium text-gray-800">
                        {item.ingredientName || item.name}
                      </p>
                      <p className="text-xs text-gray-400">
                        {item.quantity} {item.unit}
                      </p>
                    </div>
                    <ExpiryTag days={days} />
                  </div>
                );
              })}
              {expiring.length > 7 && (
                <p className="text-xs text-gray-400 text-center pt-1">
                  +{expiring.length - 7} više
                </p>
              )}
            </div>
          )}
        </div>

        {/* Available recipes */}
        <div className="bg-white rounded-2xl shadow-sm border border-gray-100 p-6">
          <div className="flex items-center justify-between mb-5">
            <h2 className="text-base font-semibold text-gray-900 flex items-center gap-2">
              <ChefHat className="w-4 h-4 text-green-600" />
              Dostupni recepti
            </h2>
            <Link to="/recipes" className="flex items-center gap-1 text-sm text-green-600 hover:text-green-700 font-medium">
              Svi recepti <ArrowRight className="w-3 h-3" />
            </Link>
          </div>

          {recipes.length === 0 ? (
            <div className="text-center py-8">
              <p className="text-3xl mb-2">🛒</p>
              <p className="text-gray-400 text-sm">Dodajte namirnice da vidite dostupne recepte</p>
            </div>
          ) : (
            <div className="space-y-2">
              {recipes.slice(0, 7).map((recipe, i) => (
                <div
                  key={recipe.id || i}
                  className="px-3 py-2.5 rounded-xl bg-green-50 hover:bg-green-100 transition-colors"
                >
                  <p className="text-sm font-medium text-green-800">{recipe.name}</p>
                  {recipe.description && (
                    <p className="text-xs text-green-600 mt-0.5 line-clamp-1">{recipe.description}</p>
                  )}
                </div>
              ))}
              {recipes.length > 7 && (
                <p className="text-xs text-gray-400 text-center pt-1">
                  +{recipes.length - 7} više
                </p>
              )}
            </div>
          )}
        </div>
      </div>

      {/* Almost available preview */}
      {almostAvailable.length > 0 && (
        <div className="mt-6 bg-white rounded-2xl shadow-sm border border-gray-100 p-6">
          <div className="flex items-center justify-between mb-5">
            <h2 className="text-base font-semibold text-gray-900 flex items-center gap-2">
              <Clock className="w-4 h-4 text-blue-500" />
              Skoro dostupni recepti
              <span className="text-xs text-gray-400 font-normal">(nedostaje 1–2 sastojka)</span>
            </h2>
            <Link to="/recipes" className="flex items-center gap-1 text-sm text-green-600 hover:text-green-700 font-medium">
              Pogledaj sve <ArrowRight className="w-3 h-3" />
            </Link>
          </div>
          <div className="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-3">
            {almostAvailable.slice(0, 6).map((recipe, i) => {
              const missing = recipe.missingIngredients || [];
              return (
                <div key={recipe.id || i} className="p-3 rounded-xl bg-blue-50 border border-blue-100">
                  <p className="text-sm font-medium text-blue-900">{recipe.name}</p>
                  {missing.length > 0 && (
                    <p className="text-xs text-blue-500 mt-1">
                      Nedostaje: {missing.map((m) => (typeof m === 'string' ? m : m.name)).join(', ')}
                    </p>
                  )}
                </div>
              );
            })}
          </div>
        </div>
      )}
    </Layout>
  );
}
