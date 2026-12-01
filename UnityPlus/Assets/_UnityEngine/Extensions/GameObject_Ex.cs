using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
    public static class GameObject_Ex
    {
        /// <summary>
        /// Gets every component attached to the GameObject, including its <see cref="Transform"/>.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Component[] GetComponents( this GameObject gameObject )
        {
            return gameObject.GetComponents<Component>();
        }

        /// <summary>
        /// Gets every component attached to the GameObject, including its <see cref="Transform"/>.
        /// </summary>
        /// <param name="results">The list to be filled with returned components. It is resized to match the number of components found.</param>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static void GetComponents( this GameObject gameObject, List<Component> results )
        {
            gameObject.GetComponents<Component>( results );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static void GetComponentsInChildren( this GameObject gameObject, List<Component> results )
        {
            gameObject.GetComponentsInChildren<Component>( results );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Component[] GetComponentsInChildren( this GameObject gameObject )
        {
            return gameObject.GetComponentsInChildren<Component>();
        }

        /// <summary>
        /// Checks if the GameObject has a component of a specified type.
        /// </summary>
        /// <remarks>
        /// Don't use this overload if you want to later do something with the component.
        /// Use <see cref="GameObject.GetComponent{T}"/> or <see cref="HasComponent{T}(GameObject, out T)"/> instead.
        /// </remarks>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool HasComponent<T>( this GameObject gameObject )
        {
            return gameObject.TryGetComponent<T>( out _ );
        }

        /// <summary>
        /// Checks if the GameObject has a component of a specified type. Additionally returns the component, if present.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool HasComponent<T>( this GameObject gameObject, out T component )
        {
            return gameObject.TryGetComponent( out component );
        }

        /// <summary>
        /// Checks if the GameObject or any of its children (recursive) have a component of a specified type.
        /// </summary>
        /// <remarks>
        /// Don't use this overload if you want to later do something with the component.
        /// Use <see cref="GameObject.GetComponentInChildren{T}()"/> or <see cref="HasComponentInChildren{T}(GameObject, out T)"/> instead.
        /// </remarks>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool HasComponentInChildren<T>( this GameObject gameObject )
        {
            return HasComponentInChildren<T>( gameObject, out _ );
        }

        /// <summary>
        /// Checks if the GameObject or any of its children (recursive) have a component of a specified type. Additionally returns the component, if present.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool HasComponentInChildren<T>( this GameObject gameObject, out T component )
        {
            component = gameObject.GetComponentInChildren<T>();
            return component is not null && (component is not Object uo || uo != null);
        }

        /// <summary>
        /// A version of <see cref="GameObject.AddComponent(Type)"/> that is safe to use with <see cref="Transform"/> and <see cref="RectTransform"/>.
        /// </summary>
        public static Component GetTransformOrAddComponent( this GameObject gameObject, Type componentType )
        {
            if( componentType == null )
                throw new ArgumentNullException( nameof( componentType ) );

            if( componentType == typeof( Transform ) ||
                (componentType == typeof( RectTransform ) && gameObject.transform is RectTransform) )
            {
                return gameObject.transform;
            }

            return gameObject.AddComponent( componentType );
        }

        /// <summary>
        /// Gets an existing component of type <typeparamref name="T"/> on the GameObject, or adds one if not present.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static T GetOrAddComponent<T>( this GameObject gameObject ) where T : Component
        {
            if( !gameObject.TryGetComponent<T>( out var comp ) )
            {
                comp = gameObject.AddComponent<T>();
            }
            return comp;
        }

        /// <summary>
        /// Checks if the GameObject is contained in a given layer mask.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool IsInLayerMask( this GameObject gameObject, uint layerMask )
        {
            return ((1u << gameObject.layer) & layerMask) != 0;
        }

        /// <summary>
        /// Checks if the GameObject is contained in a given <see cref="LayerMask"/>.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool IsInLayerMask( this GameObject gameObject, LayerMask layerMask )
        {
            return ((1 << gameObject.layer) & layerMask.value) != 0;
        }

        public static void SetLayer( this GameObject gameObject, int layer, bool recursive = false )
        {
            if( (uint)layer > 31 )
                throw new ArgumentOutOfRangeException( nameof( layer ), layer, "Unity layers must be in range [0, 31]." );

            if( recursive )
            {
                SetLayerRecursive( gameObject.transform, layer );
            }
            else
            {
                gameObject.layer = layer;
            }
        }

        private static void SetLayerRecursive( Transform transform, int layer )
        {
            transform.gameObject.layer = layer;
            for( int i = 0, count = transform.childCount; i < count; i++ )
            {
                SetLayerRecursive( transform.GetChild( i ), layer );
            }
        }
    }
}