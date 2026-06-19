const routes=[
    {path:'/home',component:home},
    {path:'/meeting',component:meeting},
    {path:'/meetingRoom',component:meetingRoom}
]

const router = new VueRouter({
    routes
})

const app=new Vue({
    router
}).$mount('#app')