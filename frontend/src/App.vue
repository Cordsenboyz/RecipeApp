<script setup lang="ts">
import { onMounted, ref } from 'vue'

interface Recipe {
  id: number
  title: string
  description: string | null
  servings: number
  minutes: number
}

const recipes = ref<Recipe[]>([])
const error = ref('')

onMounted(async () => {
  const response = await fetch('/api/recipes')
  if (!response.ok) {
    error.value = 'Could not load recipes'
    return
  }
  recipes.value = await response.json()
})
</script>

<template>
  <main>
    <h1>Recipes</h1>
    <p v-if="error">{{ error }}</p>
    <ul>
      <li v-for="recipe in recipes" :key="recipe.id">
        {{ recipe.title }} ({{ recipe.minutes }} min)
      </li>
    </ul>
  </main>
</template>