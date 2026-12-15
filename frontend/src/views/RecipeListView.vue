<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'

interface RecipeSummary {
  id: number
  title: string
  description: string | null
  servings: number
  minutes: number
}

const recipes = ref<RecipeSummary[]>([])
const search = ref('')
const maxMinutes = ref<number | ''>('')
const error = ref('')
const loading = ref(true)
let activeRequest: AbortController | undefined

async function loadRecipes() {
  activeRequest?.abort()
  if (maxMinutes.value !== '' &&
    (!Number.isInteger(maxMinutes.value) || maxMinutes.value < 1 || maxMinutes.value > 2147483647)) {
    loading.value = false
    error.value = 'Enter a positive whole number of minutes.'
    return
  }

  const request = new AbortController()
  activeRequest = request
  const params = new URLSearchParams()
  const term = search.value.trim()
  if (term) params.set('search', term)
  if (maxMinutes.value !== '') params.set('maxMinutes', String(maxMinutes.value))

  loading.value = true
  error.value = ''
  try {
    const query = params.toString()
    const response = await fetch(`/api/recipes${query ? `?${query}` : ''}`, { signal: request.signal })
    if (!response.ok) throw new Error('Could not load recipes')
    const result: RecipeSummary[] = await response.json()
    if (!request.signal.aborted) recipes.value = result
  } catch {
    if (!request.signal.aborted) error.value = 'Could not load recipes.'
  } finally {
    if (!request.signal.aborted) loading.value = false
  }
}

function clearFilters() {
  search.value = ''
  maxMinutes.value = ''
  void loadRecipes()
}

onMounted(() => { void loadRecipes() })
onUnmounted(() => activeRequest?.abort())
</script>

<template>
  <main>
    <h1>Recipes</h1>
    <form @submit.prevent="loadRecipes">
      <label for="recipe-search">Recipe title</label>
      <input id="recipe-search" v-model="search" type="search" />
      <label for="max-minutes">Maximum time in minutes</label>
      <input id="max-minutes" v-model="maxMinutes" type="number" min="1" max="2147483647" step="1" />
      <button type="submit">Search</button>
      <button type="button" @click="clearFilters">Clear filters</button>
    </form>
    <p v-if="loading" role="status">Loading recipes…</p>
    <p v-else-if="error" role="alert">{{ error }}</p>
    <p v-else-if="!recipes.length">No recipes found.</p>
    <ul v-else>
      <li v-for="recipe in recipes" :key="recipe.id">
        <RouterLink :to="{ name: 'recipe-detail', params: { id: recipe.id } }">
          {{ recipe.title }}
        </RouterLink>
        ({{ recipe.minutes }} min)
      </li>
    </ul>
  </main>
</template>
