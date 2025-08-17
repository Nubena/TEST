<script setup lang="ts">

defineProps<{
  image: string
  title: string
  to: string | object
}>()
</script>

<template>
  <router-link :to="to" class="menu-image-link no-interaction">
    <v-card
      width="300"
      height="400"
      rounded="lg"
      elevation="24"
    >
    <div class="image-wrapper">
        <v-img
          :src="image"
          height="100%"
          class="image"
          cover
        >
          <div class="overlay">
            <span class="title">{{ title }}</span>
          </div>
        </v-img>
      </div>
    </v-card>
  </router-link>
</template>

<style scoped>
.menu-image-link {
  text-decoration: none;
  display: inline-block;
  transition: transform 0.3s ease;
}

.menu-image-card {
  cursor: pointer;
  overflow: hidden;
  border-radius: 12px;
  transition: transform 0.3s ease;
}

.image {
  transition: transform 0.5s ease;
}

.overlay {
  position: absolute;
  bottom: 0;
  width: 100%;
  background-color: rgba(0, 0, 0, 0.6);
  padding: 16px;
  text-align: center;
}

.title {
  color: white;
  font-weight: 600;
  font-size: 1.7rem;
  text-shadow: 1px 1px 3px rgba(0, 0, 0, 0.8);
  transition: transform 0.3s ease;
  display: inline-block;
}

.image-wrapper {
  overflow: hidden;
  height: 100%;
  position: relative;
}

.image-wrapper :deep(.v-img__img) {
  transition: transform 0.5s ease;
}

.menu-image-link:hover .image-wrapper :deep(.v-img__img) {
  transform: scale(1.08);
}

.no-interaction {
  user-select: none;
  -webkit-user-drag: none;
}

</style>
