import { describe, it, expect } from 'vitest'
import { defineComponent, h } from 'vue'
import { createMemoryHistory, createRouter } from 'vue-router'
import { mount } from '@vue/test-utils'
import App from '../App.vue'

describe('App', () => {
  it('renders the component for the current route', async () => {
    const RecipesPage = defineComponent({
      render: () => h('h1', 'Recipes'),
    })
    const router = createRouter({
      history: createMemoryHistory(),
      routes: [{ path: '/', component: RecipesPage }],
    })

    await router.push('/')
    await router.isReady()

    const wrapper = mount(App, {
      global: { plugins: [router] },
    })

    expect(wrapper.get('h1').text()).toBe('Recipes')
    wrapper.unmount()
  })
})
