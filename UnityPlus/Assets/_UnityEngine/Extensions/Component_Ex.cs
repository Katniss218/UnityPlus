using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine
{
    public static class Component_Ex
    {
        private static class ComponentListCache<T>
        {
            public static readonly List<T> List = new List<T>();
        }

        /// <summary>
        /// Gets every component attached to the component's GameObject, including <see cref="Transform"/>.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Component[] GetComponents( this Component component )
        {
            return component.GetComponents<Component>();
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static void GetComponentsInChildren( this Component component, List<Component> results )
        {
            component.GetComponentsInChildren<Component>( results );
        }

        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static Component[] GetComponentsInChildren( this Component component )
        {
            return component.GetComponentsInChildren<Component>();
        }

        /// <summary>
        /// Gets every component attached to the component's GameObject, including its <see cref="Transform"/>.
        /// </summary>
        /// <param name="results">The list to be filled with returned components. It is resized to match the number of components found.</param>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static void GetComponents( this Component component, List<Component> results )
        {
            component.GetComponents<Component>( results );
        }

        /// <summary>
        /// Checks if the component's GameObject has a component of a specified type.
        /// </summary>
        /// <remarks>
        /// Don't use this overload if you want to later do something with the component.
        /// Use <see cref="Component.GetComponent{T}"/> or <see cref="HasComponent{T}(Component, out T)"/> instead.
        /// </remarks>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool HasComponent<T>( this Component component )
        {
            return component.TryGetComponent<T>( out _ );
        }

        /// <summary>
        /// Checks if the component's GameObject has a component of a specified type. Additionally returns the component, if present.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool HasComponent<T>( this Component comp, out T component )
        {
            return comp.TryGetComponent( out component );
        }

        /// <summary>
        /// Checks if the component's GameObject has a component of a specified type that is not the instance specified in the parameter.
        /// </summary>
        public static bool HasComponentOtherThan<T>( this Component comp, T otherThanThis )
        {
            if( !comp.TryGetComponent<T>( out var first ) )
            {
                return false;
            }

            if( !ReferenceEquals( otherThanThis, first ) && first is not null && (first is not Object uo || uo != null) )
            {
                return true;
            }

            List<T> list = ComponentListCache<T>.List; // Not thread safe, but unity is not thread-safe anyway so :shrug:
            try
            {
                comp.GetComponents<T>( list );
                for( int i = 0; i < list.Count; i++ )
                {
                    T item = list[i];
                    if( !ReferenceEquals( otherThanThis, item ) && item is not null && (item is not Object itemObj || itemObj != null) )
                    {
                        return true;
                    }
                }
                return false;
            }
            finally
            {
                list.Clear();
            }
        }

        /// <summary>
        /// Checks if the component's GameObject or any of its children (recursive) have a component of a specified type.
        /// </summary>
        /// <remarks>
        /// Don't use this overload if you want to later do something with the component.
        /// Use <see cref="Component.GetComponentInChildren{T}()"/> or <see cref="HasComponentInChildren{T}(Component, out T)"/> instead.
        /// </remarks>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool HasComponentInChildren<T>( this Component component )
        {
            return HasComponentInChildren<T>( component, out _ );
        }

        /// <summary>
        /// Checks if the component's GameObject or any of its children (recursive) have a component of a specified type. Additionally returns the component, if present.
        /// </summary>
        [MethodImpl( MethodImplOptions.AggressiveInlining )]
        public static bool HasComponentInChildren<T>( this Component comp, out T component )
        {
            component = comp.GetComponentInChildren<T>();
            return !(component is null) && (!(component is Object uo) || uo != null);
        }
    }
}